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
    public class EntireClassInClassRoutineBLL
    {
        private readonly IRepository<ClassRoutineDetails> classRoutineDetailsRepository;
        private readonly IRepository<ClassSubject> classSubjectRepository;
        private readonly IRepository<ClassRoutine> classRoutineRepository;
        private readonly IRepository<Subject> subjectRepository;
        public EntireClassInClassRoutineBLL(IRepository<ClassRoutineDetails> classRoutineDetailsRepository,
            IRepository<ClassSubject> classSubjectRepository, IRepository<ClassRoutine> classRoutineRepository,
            IRepository<Subject> subjectRepository)
        {
            this.classRoutineDetailsRepository = classRoutineDetailsRepository;
            this.classSubjectRepository = classSubjectRepository;
            this.classRoutineRepository = classRoutineRepository;
            this.subjectRepository = subjectRepository;
        }
        public async Task<ResponseMessage> CreateEntireClassInClassRoutine(List<EntireClassInClassRoutineViewModel>
            models, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    long id = await IdGenerator.GenerateChildClassIdAsync<ClassRoutineDetails>
                        (await classRoutineDetailsRepository.GetAsync());
                    List<ClassRoutineDetails> classRoutineDetails = new List<ClassRoutineDetails>();
                    foreach (EntireClassInClassRoutineViewModel model in models)
                    {
                        ClassRoutineDetails classRoutineDetail = new ClassRoutineDetails
                        {
                            Id = id + 1,
                            ClassDayId = model.ClassDayId,
                            ClassSettingId = model.ClassSettingId,
                            ClassPeriodId = model.ClassPeriodId,
                            ClassRoutineId = model.ClassRoutineId,
                            ClassSubjectId = model.ClassSubjectId,
                            SubjectTeacherId = model.SubjectTeacherId
                        };
                        id++;
                        classRoutineDetails.Add(classRoutineDetail);
                    }
                    List<ClassRoutineDetails> result = await classRoutineDetailsRepository.AddRangeAsync(classRoutineDetails);
                    if (result != null)
                    {
                        response.Message = "Class routine Creates Successfully.";
                        response.ResponseObj = result;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Routine! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEntireClassInClassRoutine(List<EntireClassInClassRoutineViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    List<ClassRoutineDetails> updateClassRoutineDetails = new List<ClassRoutineDetails>();
                    List<ClassRoutineDetails> addClassRoutineDetails = new List<ClassRoutineDetails>();
                    IEnumerable<ClassRoutineDetails> existClassRoutineDetails = await classRoutineDetailsRepository.GetAsync();
                    long id = 0;
                    foreach (EntireClassInClassRoutineViewModel model in models)
                    {
                        if (model.ClassRoutineDetailsId > 0)
                        {
                            ClassRoutineDetails classRoutineDetail = existClassRoutineDetails.Where(x =>
                            x.Id == model.ClassRoutineDetailsId).FirstOrDefault();

                            classRoutineDetail.ClassSubjectId = model.ClassSubjectId;
                            classRoutineDetail.SubjectTeacherId = model.SubjectTeacherId;

                            updateClassRoutineDetails.Add(classRoutineDetail);
                        }
                        else
                        {
                            if (id == 0)
                            {
                                id = await IdGenerator.GenerateChildClassIdAsync<ClassRoutineDetails>
                                    (await classRoutineDetailsRepository.GetAsync());
                            }
                            ClassRoutineDetails classRoutineDetail = new ClassRoutineDetails
                            {
                                Id = id + 1,
                                ClassDayId = model.ClassDayId,
                                ClassSettingId = model.ClassSettingId,
                                ClassPeriodId = model.ClassPeriodId,
                                ClassRoutineId = model.ClassRoutineId,
                                ClassSubjectId = model.ClassSubjectId,
                                SubjectTeacherId = model.SubjectTeacherId
                            };
                            id++;
                            addClassRoutineDetails.Add(classRoutineDetail);
                        }
                    }
                    List<ClassRoutineDetails> result = await classRoutineDetailsRepository.UpdateRangeAsync(updateClassRoutineDetails);
                    await classRoutineDetailsRepository.AddRangeAsync(addClassRoutineDetails);
                    if (result != null)
                    {
                        response.ResponseObj = result;
                        response.Message = " Class Routine Updated Successfully.";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Class Routine! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEntireClassInClassRoutine(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (token.UserRoles.Count > 0 && id > 0)
                {
                    ClassRoutineDetails classRoutineDetails = await classRoutineDetailsRepository.GetAsync(id);
                    if (classRoutineDetails != null)
                    {
                        ClassRoutine classRoutine = await classRoutineRepository.GetAsync(classRoutineDetails.ClassRoutineId);
                        if (DataController.IsReturnable(classRoutine, token))
                        {
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = AsignDataToEntireClassInClassRoutineViewModel(classRoutineDetails);
                        }
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchByClassNdRoutineId(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    ClassRoutineDetails classRoutineDetails = JsonConvert.DeserializeObject<ClassRoutineDetails>(requestObject.Content);
                    if (classRoutineDetails != null)
                    {
                        ClassRoutine classRoutine = await classRoutineRepository.GetAsync(classRoutineDetails.ClassRoutineId);
                        List<ClassRoutineDetails> allRoutineDetails = await classRoutineDetailsRepository.FilterListAsync(x =>
                            x.ClassRoutineId == classRoutine.Id);
                        if (DataController.IsReturnable(classRoutine, token))
                        {
                            var result = await classRoutineDetailsRepository.FilterListAsync(x =>
                            x.ClassSettingId == classRoutineDetails.ClassSettingId && x.ClassRoutineId == classRoutineDetails.ClassRoutineId);

                            IEnumerable<IGrouping<byte, ClassRoutineDetails>> lstClassRoutineDetails = result.GroupBy(x => x.ClassDayId);
                            List<ClassSubject> classSubjects = await classSubjectRepository.FilterListAsync(x =>
                                x.ClassSettingId == classRoutineDetails.ClassSettingId
                                && (x.InstituteId == classRoutine.InstituteId || x.InstituteId == 0) && x.Status == (byte)Status.Active);

                            List<Subject> subjects = await subjectRepository.FilterListAsync(x =>
                                (x.InstituteId == classRoutine.InstituteId || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                            var classSubjectDetails = classSubjects.Join(subjects, clSub => clSub.SubjectId, sub => sub.Id, (clsSub, subject) =>
                                new ClassSubjectDetailsViewModel
                                {
                                    Status = clsSub.Status,
                                    SubjectName = subject.SubjectName,
                                    Id = clsSub.Id
                                }).ToList();

                            List<Designation> teacherDesignation = await ApiHelper.ApiPostAsync<List<Designation>>("0", "Designation/search", accessToken);

                            teacherDesignation = teacherDesignation.FindAll(x => x.EmployeeTypeId == 1
                                   && (x.InstituteId == classRoutine.InstituteId || x.InstituteId == 0) && x.Status == (byte)Status.Active);

                            List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                            employees = employees.FindAll(x => teacherDesignation.Select(y => y.Id).Contains(x.DesignationId)
                                && (x.InstituteId == classRoutine.InstituteId || x.InstituteId == 0) && x.Status == (byte)EmployeeStatus.Approved);

                            List<ClassPeriodDetailsViewModel> classPeriodDetailsViewModels = new List<ClassPeriodDetailsViewModel>();
                            InstituteInfoViewModel model = new InstituteInfoViewModel { CampusId = token.CampusID, InstituteId = token.InstituteID };
                            List<ClassPeriod> classPeriods = await DataController.GetDataList<ClassPeriod>(token, model);
                            foreach (ClassPeriod classPeriod in classPeriods)
                            {

                                ClassPeriodDetailsViewModel classPeriodDetailsViewModel = new ClassPeriodDetailsViewModel
                                {
                                    Id = classPeriod.Id,
                                    PeriodName = classPeriod.PeriodName,
                                    PeriodFromTime = classPeriod.PeriodFromTime,
                                    PeriodEndTime = classPeriod.PeriodEndTime,
                                    PeriodFromTimeString = Formater.FormatTime12Hour(classPeriod.PeriodFromTime),
                                    PeriodEndTimeString = Formater.FormatTime12Hour(classPeriod.PeriodEndTime),
                                    PeriodSequence = classPeriod.PeriodSequence
                                };
                                classPeriodDetailsViewModels.Add(classPeriodDetailsViewModel);
                            }
                            AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(classRoutine.AcademicYearId.ToString(), "AcademicYear/search", accessToken);

                            List<HolidaySetting> holidaySettings = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);
                            holidaySettings = holidaySettings.FindAll(x => x.AcademicYearId == academicYear.Id && x.InstituteId == token.InstituteID
                               && x.CampusId == token.CampusID && x.DayTypeId == (byte)DayType.Weekend);
                            (List<ValueAndId> days, List<string> daysOfWeeks) = ApplicableDateCounter.GetWeekDays(holidaySettings);
                            if (lstClassRoutineDetails.Count() > 0)
                            {
                                UpdateCalssRoutineViewModel updateCalssRoutineViewModel = new UpdateCalssRoutineViewModel();
                                updateCalssRoutineViewModel.ClassPeriods = classPeriodDetailsViewModels;
                                List<UpdateRoutineDetailsData> updateRoutineDetailsDatas = new List<UpdateRoutineDetailsData>();
                                for (int i = 1; i <= 7; i++)
                                {
                                    if (!daysOfWeeks.Contains(Enum.GetName(typeof(DaysOfWeek), i)))
                                    {
                                        IGrouping<byte, ClassRoutineDetails> routineDetails = lstClassRoutineDetails.FirstOrDefault(x => x.Key == i);

                                        UpdateRoutineDetailsData updateRoutineDetailsData = new UpdateRoutineDetailsData()
                                        {
                                            DaysId = i,
                                            DaysName = Enum.GetName(typeof(DaysOfWeek), i),
                                            ClassSubjects = classSubjectDetails,
                                            Employees = employees
                                        };
                                        if (routineDetails != null)
                                        {
                                            List<ClassRoutineDetails> classRoutineDetailsToReturn = new List<ClassRoutineDetails>();
                                            var data = routineDetails.ToList();
                                            foreach (var period in updateCalssRoutineViewModel.ClassPeriods)
                                            {
                                                var foundedRoutineDetails = data.Find(x => x.ClassPeriodId == period.Id);
                                                if (foundedRoutineDetails != null)
                                                {
                                                    classRoutineDetailsToReturn.Add(foundedRoutineDetails);
                                                }
                                                else
                                                {
                                                    ClassRoutineDetails details = new ClassRoutineDetails
                                                    {
                                                        Id = 0,
                                                        ClassDayId = routineDetails.First().ClassDayId,
                                                        ClassPeriodId = (long)period.Id
                                                    };
                                                    classRoutineDetailsToReturn.Add(details);
                                                }
                                            }
                                            updateRoutineDetailsData.ClassRoutineDetails = classRoutineDetailsToReturn;
                                            updateRoutineDetailsDatas.Add(updateRoutineDetailsData);
                                        }
                                        else
                                        {
                                            updateRoutineDetailsData.ClassRoutineDetails = updateCalssRoutineViewModel.ClassPeriods
                                                .Select(x => new ClassRoutineDetails
                                                {
                                                    ClassPeriodId = (long)x.Id,
                                                    ClassDayId = (byte)i,
                                                    Id = 0
                                                }).ToList();
                                            updateRoutineDetailsDatas.Add(updateRoutineDetailsData);
                                        }
                                    }
                                    updateCalssRoutineViewModel.UpdateRoutineDetailsDatas = updateRoutineDetailsDatas;
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.ResponseObj = new
                                    {
                                        updateData = updateCalssRoutineViewModel,
                                        isUpdate = true,
                                        lstClassSubject = classSubjectDetails
                                    };
                                }
                            }
                            else
                            {
                                foreach (var day in daysOfWeeks)
                                {
                                    var foundDay = days.Find(x => x.Name == day);
                                    if (foundDay != null)
                                    {
                                        days.Remove(foundDay);
                                    }
                                }
                                response.ResponseObj = new
                                {
                                    days = days,
                                    lstClassPeriod = classPeriodDetailsViewModels,
                                    isUpdate = false,
                                    lstClassSubject = classSubjectDetails,
                                    teacher = employees,
                                    routineDetails = allRoutineDetails
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ClassRoutineDetails classRoutineDetails = await classRoutineDetailsRepository.GetAsync(id);

                    if (classRoutineDetails != null && DataController.IsReturnable(classRoutineDetails, token))
                    {
                        EntireClassInClassRoutineViewModel entireClassInClassRoutineViewModel = new EntireClassInClassRoutineViewModel();

                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Employee Information";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public EntireClassInClassRoutineViewModel AsignDataToEntireClassInClassRoutineViewModel(ClassRoutineDetails classRoutineDetails)
        {
            EntireClassInClassRoutineViewModel entireClassInClassRoutineViewModel = new EntireClassInClassRoutineViewModel
            {
                ClassDayId = classRoutineDetails.ClassDayId,
                ClassSettingId = classRoutineDetails.ClassSettingId,
                ClassPeriodId = classRoutineDetails.ClassPeriodId,
                ClassRoutineDetailsId = classRoutineDetails.Id,
                ClassRoutineId = classRoutineDetails.ClassRoutineId,
                ClassSubjectId = classRoutineDetails.ClassSubjectId,
            };
            return entireClassInClassRoutineViewModel;
        }
    }
}
