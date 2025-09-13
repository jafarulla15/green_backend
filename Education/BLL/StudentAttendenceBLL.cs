using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class StudentAttendenceBLL
    {
        private readonly IRepository<ClassPeriod> classPeriodRepository;
        private readonly IRepository<ClassRoutineDetails> classRoutineDetailsRepository;
        private readonly IRepository<ShiftSection> shiftSectionRepository;
        private readonly IRepository<Student> studentRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        private readonly IRepository<ClassRoutine> classRoutineRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<StudentAttendance> studentAttendanceRepository;
        public StudentAttendenceBLL(IRepository<ClassPeriod> classPeriodRepository, IRepository<ShiftSection> shiftSectionRepository,
            IRepository<ClassRoutineDetails> classRoutineDetailsRepository, IRepository<Student> studentRepository,
            IRepository<StudentAttendance> studentAttendanceRepository, IRepository<ClassName> classNameRepository,
            IRepository<ClassSetting> classSettingRepository, IRepository<ClassRoutine> classRoutineRepository)
        {
            this.classPeriodRepository = classPeriodRepository;
            this.classRoutineDetailsRepository = classRoutineDetailsRepository;
            this.shiftSectionRepository = shiftSectionRepository;
            this.studentRepository = studentRepository;
            this.classSettingRepository = classSettingRepository;
            this.classRoutineRepository = classRoutineRepository;
            this.classNameRepository = classNameRepository;
            this.studentAttendanceRepository = studentAttendanceRepository;
        }
        public async Task<ResponseMessage> CreateStudentAttendence(StudentAttendanceViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    bool isUpdate = false;
                    List<StudentAttendanceDetails> attendanceDetails = new List<StudentAttendanceDetails>();
                    StudentAttendance studentAttendance = new StudentAttendance();
                    StudentAttendance oldStudentAttendance = new StudentAttendance();
                    if (model.HasAttendanceOnThisDay)
                    {
                        studentAttendance = await studentAttendanceRepository.GetAsync(model.Id);
                        oldStudentAttendance = HistoryDetector.CloneObject<StudentAttendance>(studentAttendance);
                        List<StudentAttendanceDetails> existsAttendanceDetails = JsonConvert.DeserializeObject<List<StudentAttendanceDetails>>
                            (studentAttendance.AttendanceDetails);

                        StudentAttendanceDetails studentAttendanceDetails = existsAttendanceDetails.FirstOrDefault(
                            x => x.ClassRoutineDetailsId == model.ClassRoutineDetailsId);
                        if (studentAttendanceDetails != null)
                        {
                            isUpdate = true;
                            studentAttendanceDetails.SequenceDetails = model.sequenceDetails.Select(x => new SequenceDetails
                            { StudentId = x.StudentId, Sequence = x.Sequence }).ToList();
                        }
                        attendanceDetails.AddRange(existsAttendanceDetails);
                    }
                    else
                    {
                        long id = await IdGenerator.GenerateChildClassIdAsync<StudentAttendance>(await studentAttendanceRepository.GetAsync());
                        studentAttendance = new StudentAttendance
                        {
                            Id = id + 1,
                            CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                            Date = AppHelper.GetDateWithTimeSpan(model.Date),
                            InstituteId = token.InstituteID,
                            Status = (byte)Status.Active
                        };
                    }
                    if (!isUpdate)
                    {
                        StudentAttendanceDetails details = new StudentAttendanceDetails()
                        {
                            ClassRoutineDetailsId = model.ClassRoutineDetailsId
                        };
                        details.SequenceDetails = model.sequenceDetails.Select(x => new SequenceDetails
                        { StudentId = x.StudentId, Sequence = x.Sequence }).ToList();
                        attendanceDetails.Add(details);
                    }
                    studentAttendance.AttendanceDetails = JsonConvert.SerializeObject(attendanceDetails);
                    StudentAttendance result = null;
                    if (model.HasAttendanceOnThisDay)
                    {
                        studentAttendance = HistoryDetector.ObjectChangeDetector<StudentAttendance>(oldStudentAttendance, studentAttendance, token, out bool isChanges);
                        if (isChanges)
                        {
                            result = await studentAttendanceRepository.UpdateAsync(studentAttendance);
                        }
                    }
                    else
                        (studentAttendance, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StudentAttendance>("Create", studentAttendance, token);
                    result = await studentAttendanceRepository.AddAsync(studentAttendance);

                    response.Message = "Student attendence added successfully!";
                    response.ResponseObj = result;
                    response.StatusCode = (byte)StatusCode.Success;
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed to add student attendence! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> GenerateAttendenceSheet(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                EmployeeViewModel employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                if (employee != null)
                {
                    var setting = new { periodId = 0, attendanceDate = DateTime.Now };
                    dynamic data = JsonConvert.DeserializeObject(requestObject.Content, setting.GetType());
                    ClassPeriod classPeriods = await classPeriodRepository.GetAsync((long)data.periodId);
                    DateTime date = data.attendanceDate;
                    DayOfWeek dayOfWeek = date.DayOfWeek;
                    int dayId = (int)Enum.Parse(typeof(DaysOfWeek), dayOfWeek.ToString());
                    if (classPeriods != null)
                    {
                        ClassRoutineDetails classRoutineDetails = await classRoutineDetailsRepository.FilterOneAsync(x =>
                            x.SubjectTeacherId == token.PersonId && x.ClassPeriodId == classPeriods.Id
                            && x.ClassDayId == dayId);
                        if (classRoutineDetails == null)
                        {
                            response.Message = "You don't have any class routine to add attendance.";
                            response.StatusCode = (byte)StatusCode.Failed;
                            return response;
                        }
                        else
                        {
                            StudentAttendance studentAttendances = null;

                            if (studentAttendances != null)
                            {
                                List<StudentAttendanceDetails> details = JsonConvert.DeserializeObject<List<StudentAttendanceDetails>>
                                    (studentAttendances.AttendanceDetails);
                                var alreadyCreatedAttendance = details.Find(x => x.ClassRoutineDetailsId == classRoutineDetails.Id);
                                if (alreadyCreatedAttendance != null)
                                {
                                    response.Message = "You have allready add attendence on this day.";
                                    response.StatusCode = (byte)StatusCode.Failed;
                                    return response;
                                }
                            }
                            ClassSetting classSetting = await classSettingRepository.GetAsync(classRoutineDetails.ClassSettingId);
                            ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
                            StudentAttendenceSheet studentAttendenceSheet = new StudentAttendenceSheet
                            {
                                Id = studentAttendances != null ? studentAttendances.Id : 0,
                                TeacherName = employee.EmployeeName,
                                ClassName = className.Name + "-" + classSetting.ClassKey,
                                PeriodName = classPeriods.PeriodName,
                                ShiftName = shiftSectionRepository.Get(classPeriods.ShiftId).ShiftSectionName,
                                AttendenceDate = Formater.FormatDateddMMyyyy(date) + "-" + Formater.GetDayName(date),
                                Date = date,
                                ClassRoutineDetailsId = classRoutineDetails.Id,
                                HasAttendanceOnThisDay = studentAttendances != null
                            };

                            List<Student> students = await studentRepository.FilterListAsync(x =>
                            x.ClassSettingId == classRoutineDetails.ClassSettingId);

                            if (students.Count > 0)
                            {
                                List<StudentWithAttendanceStatus> studentsViewModels = new List<StudentWithAttendanceStatus>();

                                foreach (Student student in students)
                                {
                                    var studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                                    StudentWithAttendanceStatus studentsViewModel = new StudentWithAttendanceStatus
                                    {
                                        StudentId = student.Id,
                                        StudentName = student.StudentName,
                                        StudentNo = student.StudentNo,
                                        ClassRoll = student.ClassRoll,
                                        FatherName = studentBasicInfo.FatherName
                                    };
                                    studentsViewModels.Add(studentsViewModel);
                                }

                                studentAttendenceSheet.Students = studentsViewModels;
                            }
                            var keys = Enum.GetValues(typeof(StudentAttendanceStatus));
                            List<ValueAndId> valueAndIds = new List<ValueAndId>();
                            foreach (var key in keys)
                            {
                                valueAndIds.Add(new ValueAndId() { Id = (int)key, Name = key.ToString() });
                            };
                            studentAttendenceSheet.AttendenceSequence = valueAndIds;
                            response.ResponseObj = studentAttendenceSheet;
                            response.StatusCode = (byte)StatusCode.Success;
                            return response;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any period to add attendance.";
                        response.StatusCode = (byte)StatusCode.Failed;
                        return response;
                    }
                }
                response.Message = "Sorry! You have not any class available in this period";
                response.StatusCode = (byte)StatusCode.Failed;

            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateStudentAttendence(StudentAttendanceViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (model != null)
                {
                    StudentAttendance studentAttendance = await studentAttendanceRepository.GetAsync((long)model.Id);
                    StudentAttendance oldstudentAttendance = HistoryDetector.CloneObject<StudentAttendance>(studentAttendance);
                    bool isChanges = false;
                    List<StudentAttendanceDetails> attendanceDetails = new List<StudentAttendanceDetails>();
                    //foreach (AttendanceDetails attendance in model.StudentAttendanceDetails)
                    //{
                    //    StudentAttendanceDetails details = new StudentAttendanceDetails()
                    //    {
                    //        StudentId = attendance.StudentId,
                    //        Sequence = attendance.Sequence,
                    //    };
                    //    attendanceDetails.Add(details);
                    //}
                    studentAttendance.AttendanceDetails = JsonConvert.SerializeObject(attendanceDetails);

                    HistoryDetector.ObjectChangeDetector<StudentAttendance>(oldstudentAttendance, studentAttendance, token, out isChanges);
                    if (isChanges)
                    {
                        StudentAttendance result = await studentAttendanceRepository.UpdateAsync(studentAttendance);
                        response.Message = "Student attendence update successfully.";
                        response.ResponseObj = result;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed to Update student attendence! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchToUpdateStudentAttendence(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long attendanceId = JsonConvert.DeserializeObject<long>(requestObject.Content);
                StudentAttendance studentAttendance = await studentAttendanceRepository.GetAsync(attendanceId);

                if (studentAttendance != null)
                {
                    EmployeeViewModel employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                    if (employee != null)
                    {
                        List<StudentAttendanceDetails> studentAttendanceDetails = JsonConvert.DeserializeObject<List<StudentAttendanceDetails>>
                                (studentAttendance.AttendanceDetails);
                        List<ClassRoutineDetails> routineDetails = await classRoutineDetailsRepository
                            .FilterListAsync(c => studentAttendanceDetails.Select(x => x.ClassRoutineDetailsId).Contains(c.Id));
                        ClassRoutineDetails classRoutineDetails = routineDetails.Find(x => x.SubjectTeacherId == employee.Id);

                        if (classRoutineDetails == null)
                        {
                            response.Message = "You didn't add attendance yet. To update first add attendance.";
                            response.StatusCode = (byte)StatusCode.Failed;
                            return response;
                        }
                        else
                        {
                            List<SequenceDetails> SequenceDetails = studentAttendanceDetails.FirstOrDefault(x => x.ClassRoutineDetailsId
                                == classRoutineDetails.Id).SequenceDetails;
                            ClassPeriod classPeriods = await classPeriodRepository.GetAsync(classRoutineDetails.ClassPeriodId);
                            ClassSetting classSetting = await classSettingRepository.GetAsync(classRoutineDetails.ClassSettingId);
                            ClassName className = await classNameRepository.GetAsync(classSetting.ClassNameId);
                            StudentAttendenceSheet studentAttendenceSheet = new StudentAttendenceSheet
                            {
                                Id = studentAttendance != null ? studentAttendance.Id : 0,
                                TeacherName = employee.EmployeeName,
                                ClassName = className.Name + "-" + classSetting.ClassKey,
                                PeriodName = classPeriods.PeriodName,
                                ShiftName = shiftSectionRepository.Get(classPeriods.ShiftId).ShiftSectionName,
                                AttendenceDate = Formater.FormatDateddMMyyyy(studentAttendance.Date) + "-" + Formater.GetDayName(studentAttendance.Date),
                                Date = studentAttendance.Date,
                                ClassRoutineDetailsId = classRoutineDetails.Id,
                                HasAttendanceOnThisDay = studentAttendance != null
                            };

                            List<Student> students = await studentRepository.FilterListAsync(x =>
                            x.ClassSettingId == classRoutineDetails.ClassSettingId);

                            if (students.Count > 0)
                            {
                                List<StudentWithAttendanceStatus> studentsViewModels = new List<StudentWithAttendanceStatus>();

                                foreach (Student student in students)
                                {
                                    var studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                                    SequenceDetails sequenceDetails = SequenceDetails.Find(x => x.StudentId == student.Id);
                                    StudentWithAttendanceStatus studentsViewModel = new StudentWithAttendanceStatus
                                    {
                                        StudentId = student.Id,
                                        StudentName = student.StudentName,
                                        StudentNo = student.StudentNo,
                                        ClassRoll = student.ClassRoll,
                                        FatherName = studentBasicInfo.FatherName,
                                        SequenceId = sequenceDetails != null ? sequenceDetails.Sequence : (byte)0
                                    };
                                    studentsViewModels.Add(studentsViewModel);
                                }

                                studentAttendenceSheet.Students = studentsViewModels;
                            }
                            var keys = Enum.GetValues(typeof(CommonBLL.StudentAttendanceStatus));
                            List<ValueAndId> valueAndIds = new List<ValueAndId>();
                            foreach (var key in keys)
                            {
                                valueAndIds.Add(new ValueAndId() { Id = (int)key, Name = key.ToString() });
                            };
                            studentAttendenceSheet.AttendenceSequence = valueAndIds;
                            response.ResponseObj = studentAttendenceSheet;
                            response.StatusCode = (byte)StatusCode.Success;
                            return response;
                        }
                    }
                }
                else
                {
                    response.Message = "Not found any attendance to update";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchStudentAttendanceForTable(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<StudentAttendance> studentAttendances, MonthYearSelector monthYearSelector) =
                   await DataController.GetFilteredDataWithMonthAndYears<StudentAttendance>("Date", requestObject.Content, token);

                if (studentAttendances.Count > 0)
                {
                    List<StudentAttendenceTableViewModel> studentAttendenceTableViewModels = new List<StudentAttendenceTableViewModel>();
                    var keys = Enum.GetValues(typeof(StudentAttendanceStatus));
                    List<ValueAndId> valueAndIds = new List<ValueAndId>();
                    foreach (var key in keys)
                    {
                        valueAndIds.Add(new ValueAndId() { Id = (int)key, Name = key.ToString() });
                    };
                    foreach (StudentAttendance studentAttendance in studentAttendances)
                    {
                        List<StudentAttendanceDetails> studentAttendanceDetails = JsonConvert.DeserializeObject<List<StudentAttendanceDetails>>
                            (studentAttendance.AttendanceDetails);
                        List<ClassRoutineDetails> classRoutineDetails = await classRoutineDetailsRepository
                            .FilterListAsync(x => studentAttendanceDetails.Select(y => y.ClassRoutineDetailsId).Contains(x.Id));
                        var totalClassCount = classRoutineDetails.Select(x => x.ClassSettingId).Distinct();
                        ClassRoutine classRoutine = await classRoutineRepository.GetAsync(classRoutineDetails.FirstOrDefault().ClassRoutineId);
                        ShiftSection shiftSection = await shiftSectionRepository.GetAsync(classRoutine.ShiftId);
                        StudentAttendenceTableViewModel studentAttendenceTableViewModel = new StudentAttendenceTableViewModel
                        {
                            Id = studentAttendance.Id,
                            DateString = Formater.FormatDateddMMyyyy((DateTime)studentAttendance.Date),
                            ClassCount = totalClassCount.Count(),
                            Date = studentAttendance.Date,
                            ShiftName = shiftSection.ShiftSectionName,
                            StatusName = Formater.GetEnumValueDescription<Status>(studentAttendance.Status),
                            Status = studentAttendance.Status
                        };
                        List<SequenceDetails> SequenceDetails = new List<SequenceDetails>();

                        //var test = studentAttendanceDetails.Select(x => x.SequenceDetails).ToList().;

                        foreach (var data in studentAttendanceDetails)
                        {
                            SequenceDetails.AddRange(data.SequenceDetails);
                        }
                        var attendanceSummery = SequenceDetails.GroupBy(g => g.Sequence).Select(result => new StudentAttenceSummeryViewModel
                        {
                            Count = result.Count(),
                            SequenceId = result.Key
                        }).ToList();
                        var leftIds = valueAndIds.Where(x => !attendanceSummery.Select(y => y.SequenceId).Contains((byte)x.Id))
                            .ToList();
                        attendanceSummery.AddRange(leftIds.Select(x => new StudentAttenceSummeryViewModel
                        { SequenceId = (byte)x.Id, Count = 0 }).ToList());
                        studentAttendenceTableViewModel.Summery = attendanceSummery.OrderBy(x => x.SequenceId).ToList();
                        studentAttendenceTableViewModels.Add(studentAttendenceTableViewModel);
                    }
                    response.ResponseObj = new { data = studentAttendenceTableViewModels, monthYearSelector, sequence = valueAndIds };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Student Attendence";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteStudentAttendence(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                //StudentAttendenceUpdateSearchViewModel stuAttUpdateSearchVM = JsonConvert.DeserializeObject<StudentAttendenceUpdateSearchViewModel>
                //    (requestObject.Content);
                //List<StudentAttendance> studentAttendances = await studentAttendanceRepository.FilterListAsync(x =>
                //Convert.ToDateTime(x.Date).ToShortDateString() == Convert.ToDateTime(stuAttUpdateSearchVM.Date).ToShortDateString()
                //   && x.ClassSettingId == stuAttUpdateSearchVM.ClassId && x.ShiftSectionId == stuAttUpdateSearchVM.ShiftSectionId
                //   && x.TeacherId == stuAttUpdateSearchVM.TeacherId && x.PeriodId == stuAttUpdateSearchVM.PeriodId);
                //if (studentAttendances.Count() > 0)
                //{
                //    List<StudentAttendance> result = await studentAttendanceRepository.DeleteRangeAsync(studentAttendances);
                //    response.StatusCode = (byte)StatusCode.Success;
                //    response.Message = "Student attendances delete successfully";
                //    response.ResponseObj = result;
                //}
                //else
                //{
                //    response.Message = "Sorry! Not found any student attendance";
                //    response.StatusCode = (byte)StatusCode.NotFound;
                //}
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                StudentAttendance studentAttendance = await studentAttendanceRepository.GetAsync(id);
                if (studentAttendance != null && DataController.IsReturnable(studentAttendance, token))
                {
                    List<StudentAttendanceDetails> studentAttendanceDetails = JsonConvert.DeserializeObject<List<StudentAttendanceDetails>>
                                    (studentAttendance.AttendanceDetails);

                    if (studentAttendanceDetails.Count == 0)
                    {
                        response.Message = "Not found any attendance.";
                        response.StatusCode = (byte)StatusCode.Failed;
                        return response;
                    }
                    else
                    {
                        List<SequenceDetails> sequenceDetails = new List<SequenceDetails>();
                        foreach (var item in studentAttendanceDetails)
                        {
                            sequenceDetails.AddRange(item.SequenceDetails);
                        }
                        List<StudentAttendenceSheet> studentAttendenceSheets = new List<StudentAttendenceSheet>();

                        foreach (StudentAttendanceDetails details in studentAttendanceDetails)
                        {
                            ClassRoutineDetails classRoutineDetails = await classRoutineDetailsRepository
                                .GetAsync(details.ClassRoutineDetailsId);
                            ClassSetting classSetting = await classSettingRepository.GetAsync(classRoutineDetails.ClassSettingId);

                            EmployeeViewModel employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(classRoutineDetails.SubjectTeacherId.ToString(), "Employee/search", accessToken);

                            ClassPeriod classPeriod = await classPeriodRepository.GetAsync(classRoutineDetails.ClassPeriodId);
                            ClassRoutine classRoutine = await classRoutineRepository.GetAsync(classRoutineDetails.ClassRoutineId);
                            ShiftSection shiftSection = await shiftSectionRepository.GetAsync(classRoutine.ShiftId);
                            StudentAttendenceSheet studentAttendenceSheet = new StudentAttendenceSheet
                            {
                                TeacherName = employee.EmployeeName,
                                ClassName = classNameRepository.Get(classSetting.ClassNameId).Name,
                                PeriodName = classPeriod.PeriodName,
                                ShiftName = shiftSection.ShiftSectionName,
                                AttendenceDate = Formater.FormatDateddMMyyyy(studentAttendance.Date) + "-" + Formater.GetDayName(studentAttendance.Date),
                                Date = studentAttendance.Date,
                                ClassRoutineDetailsId = classRoutineDetails.Id
                            };
                            foreach (var item in details.SequenceDetails)
                            {
                                List<StudentWithAttendanceStatus> studentWithAttendanceStatuses = new List<StudentWithAttendanceStatus>();
                                Student student = await studentRepository.GetAsync(item.StudentId);
                                if (student != null)
                                {
                                    var studentBasicInfo = JsonConvert.DeserializeObject<StudentBasicInfoJson>(student.BasicInfo);
                                    StudentWithAttendanceStatus studentWithAttendanceStatus = new StudentWithAttendanceStatus
                                    {
                                        AttendanceId = studentAttendance.Id,
                                        SequenceId = item.Sequence,
                                        StudentId = student.Id,
                                        StudentName = student.StudentName,
                                        StudentNo = student.StudentNo,
                                        ClassRoll = student.ClassRoll,
                                        MobileNo = student.MobileNo,
                                        FatherName = studentBasicInfo.FatherName,
                                        SequenceName = Formater.GetEnumValueDescription<StudentAttendanceStatus>(item.Sequence)
                                    };
                                    studentAttendenceSheet.Students.Add(studentWithAttendanceStatus);
                                }
                            }
                            studentAttendenceSheets.Add(studentAttendenceSheet);
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentAttendenceSheets;
                    }
                }
                else
                {
                    response.Message = "Sorry! Not found any student attendence";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAttendanceAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<ClassPeriod> classPeriods = await DataController.GetActiveDataListAsync<ClassPeriod>(token);
                response.ResponseObj = classPeriods;
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
