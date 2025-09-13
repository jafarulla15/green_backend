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
    public class StudentLeaveApplicationBLL
    {
        private readonly IRepository<StudentLeaveApplication> studentLeaveApplicationRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<Student> studentRepository;
        private readonly IRepository<StudentLeaveApplicationSetting> studentLeaveApplicationSettingRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        public StudentLeaveApplicationBLL(IRepository<StudentLeaveApplication> studentLeaveApplicationRepository,
            IRepository<ClassName> classNameRepository, IRepository<Student> studentRepository,
            IRepository<StudentLeaveApplicationSetting> studentLeaveApplicationSettingRepository,
            IRepository<ClassSetting> classSettingRepository)
        {
            this.studentLeaveApplicationRepository = studentLeaveApplicationRepository;
            this.classNameRepository = classNameRepository;
            this.studentRepository = studentRepository;
            this.studentLeaveApplicationSettingRepository = studentLeaveApplicationSettingRepository;
            this.classSettingRepository = classSettingRepository;
        }
        public async Task<ResponseMessage> CreateStudentLeaveApplication(StudentLeaveApplicationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<StudentLeaveApplication>(await studentLeaveApplicationRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId
                    : token.InstituteID, accessToken);
                StudentLeaveApplicationSetting studentLeaveApplicationSetting = await studentLeaveApplicationSettingRepository.FilterOneAsync(x => x.ClassSettingId.Contains(model.ClassId));
                StudentLeaveApplication studentLeaveApplication = new StudentLeaveApplication();
                studentLeaveApplication.Id = codeAndId.Id + 1;
                studentLeaveApplication.InstituteId = token.InstituteID;
                studentLeaveApplication.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                studentLeaveApplication.StudentLeaveApplicationNo = codeAndId.No;
                studentLeaveApplication.ApplicationDate = DateTime.UtcNow;
                studentLeaveApplication.AppliedTo = studentLeaveApplicationSetting.EmployeeId;
                studentLeaveApplication.StudentId = model.StudentId;
                studentLeaveApplication.AppliedFromDate = AppHelper.GetDateWithTimeSpan(model.AppliedFromDate);
                studentLeaveApplication.AppliedToDate = AppHelper.GetDateWithTimeSpan(model.AppliedToDate);
                studentLeaveApplication.LeaveSubject = model.LeaveSubject;
                studentLeaveApplication.Note = model.Note;
                studentLeaveApplication.Status = (byte)LeaveApplicationStatus.Applied;
                (studentLeaveApplication, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StudentLeaveApplication>("Create", studentLeaveApplication, token);
                StudentLeaveApplication result = await studentLeaveApplicationRepository.AddAsync(studentLeaveApplication);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Student Leave Application Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Student Leave Application! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateStudentLeaveApplication(StudentLeaveApplicationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                StudentLeaveApplication studentLeaveApplication = await studentLeaveApplicationRepository.GetAsync(model.Id);
                StudentLeaveApplication oldstudentLeaveApplication = HistoryDetector.CloneObject<StudentLeaveApplication>(studentLeaveApplication);
                if (studentLeaveApplication != null)
                {
                    studentLeaveApplication.Status = model.Status > 0 ? (byte)model.Status : studentLeaveApplication.Status;
                    if (model.Status == (byte)LeaveApplicationStatus.Approved)
                    {
                        studentLeaveApplication.ApprovedFrom = model.ApprovedForm;
                        studentLeaveApplication.ApprovedTo = model.ApprovedTo;
                        (studentLeaveApplication, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StudentLeaveApplication>("Approve",
                            studentLeaveApplication, token);
                        studentLeaveApplication = HistoryDetector.ObjectChangeDetector<StudentLeaveApplication>
                            (oldstudentLeaveApplication, studentLeaveApplication, token, out bool isChanges);
                    }
                    else if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (studentLeaveApplication, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StudentLeaveApplication>(model.ActionName,
                            studentLeaveApplication, token);
                    }
                    else
                    {
                        studentLeaveApplication.AppliedFromDate = model.AppliedFromDate;
                        studentLeaveApplication.AppliedToDate = model.AppliedToDate;
                        studentLeaveApplication.LeaveSubject = model.LeaveSubject;
                        studentLeaveApplication.Note = model.Note;
                        studentLeaveApplication = HistoryDetector.ObjectChangeDetector<StudentLeaveApplication>
                            (oldstudentLeaveApplication, studentLeaveApplication, token, out bool isChanges);
                    }

                    StudentLeaveApplication result = await studentLeaveApplicationRepository.UpdateAsync(studentLeaveApplication);
                    response.ResponseObj = await GetTableData(result, token, accessToken);
                    response.Message = AppHelper.GetResponseMessage<StudentLeaveApplication>(model.ActionName);
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Student Leave Application Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteStudentLeaveApplication(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    StudentLeaveApplication studentLeaveApplication = await studentLeaveApplicationRepository.GetAsync(id);
                    if (studentLeaveApplication != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<StudentLeaveApplication>(studentLeaveApplication))
                        {
                            await studentLeaveApplicationRepository.DeleteAsync(studentLeaveApplication);
                            response.Message = "Student Leave Application Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = studentLeaveApplication;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Student Leave Application";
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
        public async Task<ResponseMessage> SearchStudentLeaveApplication(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    StudentLeaveApplication studentLeaveApplication = await studentLeaveApplicationRepository.GetAsync(id);
                    if (studentLeaveApplication != null && DataController.IsReturnable(studentLeaveApplication, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentLeaveApplication;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<StudentLeaveApplication> studentLeaveApplications =
                        await DataController.GetDataList<StudentLeaveApplication>(token);
                    if (studentLeaveApplications.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentLeaveApplications;
                    }
                    else
                    {
                        response.Message = "Not found any Student Leave Application";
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

        public async Task<ResponseMessage> searchStudentLeaveApplicationForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<StudentLeaveApplication> studentLeaveApplications, long count) = await TableDataProvider.GetTableData2<StudentLeaveApplication>(request.Content, token);
                List<StudentLeaveApplicationDetailsViewModel> studentLeaveApplicationDetailsViewModels = new List<StudentLeaveApplicationDetailsViewModel>();
                if (studentLeaveApplications.Count > 0)
                {
                    foreach (StudentLeaveApplication studentLeaveApplication in studentLeaveApplications)
                    {
                        studentLeaveApplicationDetailsViewModels.Add(await GetTableData(studentLeaveApplication, token, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = studentLeaveApplicationDetailsViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<LeaveApplicationStatus, StudentLeaveApplication>
                            (request.Content, "Status", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<StudentLeaveApplicationDetailsViewModel> GetTableData(StudentLeaveApplication studentLeaveApplication,
            UserAuthorization token, string accessToken)
        {
           InstituteDetailsViewModel institute = await ApiHelper.ApiPostAsync<InstituteDetailsViewModel>(studentLeaveApplication.InstituteId.ToString(), "Institute/details", accessToken);

            EmployeeViewModel employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(studentLeaveApplication.AppliedTo.ToString(), "Employee/search", accessToken);

            StudentLeaveApplicationDetailsViewModel studentLeaveApplicationDetailsViewModel = new StudentLeaveApplicationDetailsViewModel
            {
                Id = studentLeaveApplication.Id,
                StudentLeaveApplicationNo = studentLeaveApplication.StudentLeaveApplicationNo,
                InstituteName = institute.InstituteName,
                InstituteAddress = institute.Address,
                ApplicationDate = studentLeaveApplication.ApplicationDate,
                ApplicationDateString = Formater.FormatDateddMMyyyy(studentLeaveApplication.ApplicationDate),
                AppliedToName = employee.EmployeeName,
                StudentName = studentRepository.Get(studentLeaveApplication.StudentId).StudentName,
                ClassRoll = studentRepository.Get(studentLeaveApplication.StudentId).ClassRoll,
                ClassName = classNameRepository.Get(classSettingRepository.Get(studentRepository.Get(studentLeaveApplication.StudentId).ClassSettingId).ClassNameId).Name,
                AppliedFromDateString = Formater.FormatDateddMMyyyy(studentLeaveApplication.AppliedFromDate),
                AppliedToDateString = Formater.FormatDateddMMyyyy(studentLeaveApplication.AppliedToDate),
                ApprovedFromString = Formater.FormatDateddMMyyyy(studentLeaveApplication.ApprovedFrom),
                ApprovedToString = Formater.FormatDateddMMyyyy(studentLeaveApplication.ApprovedTo),
                LeaveSubject = studentLeaveApplication.LeaveSubject,
                Status = studentLeaveApplication.Status,
                AppliedFromDate = studentLeaveApplication.AppliedFromDate,
                AppliedToDate = studentLeaveApplication.AppliedToDate,
                StatusName = Formater.GetEnumValueDescription<LeaveApplicationStatus>(studentLeaveApplication.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(studentLeaveApplication),
                CreatedBy = studentLeaveApplication.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(studentLeaveApplication.ActionHistory),
                IsApprovalPower = token.PersonId == studentLeaveApplication.AppliedTo ? true : false,
            };
            return studentLeaveApplicationDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    StudentLeaveApplication studentLeaveApplication = await studentLeaveApplicationRepository.GetAsync(id);

                    if (studentLeaveApplication != null)
                    {
                        InstituteViewModel institute = await ApiHelper.ApiPostAsync<InstituteViewModel>(studentLeaveApplication.InstituteId.ToString(), "Institute/search", accessToken);

                        Employee employee = await ApiHelper.ApiPostAsync<Employee>(studentLeaveApplication.AppliedTo.ToString(), "Employee/search", accessToken);

                        List<District> districts = await ApiHelper.ApiPostAsync<List<District>>(CommonData.lstDistricts.ToString(), "CommonDataList/getCommonDataList", accessToken);
                        District district = districts.Find(x => x.Id == institute.AddressDistrict);

                        StudentLeaveApplicationDetailsViewModel studentLeaveApplicationDetailsViewModel = new StudentLeaveApplicationDetailsViewModel
                        {
                            Id = studentLeaveApplication.Id,
                            StudentLeaveApplicationNo = studentLeaveApplication.StudentLeaveApplicationNo,
                            InstituteName = institute.InstituteName,
                            InstituteAddress = district.DistrictName,
                            ApplicationDateString = Formater.FormatDateddMMyyyy(studentLeaveApplication.ApplicationDate),
                            AppliedToName = employee.EmployeeName,
                            StudentName = studentRepository.Get(studentLeaveApplication.StudentId).StudentName,
                            ClassRoll = studentRepository.Get(studentLeaveApplication.StudentId).ClassRoll,
                            ClassName = classNameRepository.Get(classSettingRepository.Get(studentRepository.Get(studentLeaveApplication.StudentId).ClassSettingId).ClassNameId).Name,
                            AppliedFromDateString = Formater.FormatDateddMMyyyy(studentLeaveApplication.AppliedFromDate),
                            AppliedToDateString = Formater.FormatDateddMMyyyy(studentLeaveApplication.AppliedToDate),
                            ApprovedFromString = Formater.FormatDateddMMyyyy(studentLeaveApplication.ApprovedFrom),
                            ApprovedToString = Formater.FormatDateddMMyyyy(studentLeaveApplication.ApprovedTo),
                            LeaveSubject = studentLeaveApplication.LeaveSubject,
                            Note = studentLeaveApplication.Note,
                            Status = studentLeaveApplication.Status,
                            StatusName = Formater.GetEnumValueDescription<LeaveApplicationStatus>(studentLeaveApplication.Status),
                            ActionHistory = studentLeaveApplication.ActionHistory
                        };
                        response.ResponseObj = studentLeaveApplicationDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Student Leave Application";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                List<StudentLeaveApplication> studentLeaveApplicationes = await DataController.GetDataList<StudentLeaveApplication>(token);

                InstituteDetailsViewModel instituteDetailsViewModel = await ApiHelper.ApiPostAsync<InstituteDetailsViewModel>(token.InstituteID.ToString(), "Institute/details", accessToken);

                List<StudentLeaveApplicationSetting> studentLeaveApplicationSettings = await studentLeaveApplicationSettingRepository
                    .FilterListAsync(x => x.InstituteId == token.InstituteID && (x.CampusId == token.CampusID || token.CampusID == 0)
                    && x.Status == (byte)LeaveApplicationStatus.Approved);

                List<long> classSettingsId = studentLeaveApplicationSettings.SelectMany(x => x.ObjClassSettingsId).ToList();

                List<ClassSetting> classSettings = await DataController.GetDataListWithExpression<ClassSetting>(x => classSettingsId.Contains(x.Id)
                    && x.Status == (byte)Status.Active, token);
                List<ClassSettingAddDataModel> classSettingAddDataModels = new List<ClassSettingAddDataModel>();
                foreach (ClassSetting classSetting in classSettings)
                {
                    ClassSettingAddDataModel classSettingAddDataModel = new ClassSettingAddDataModel
                    {
                        Id = classSetting.Id,
                        ClassSettingName = classNameRepository.Get(classSetting.ClassNameId).Name + '-' + classSetting.ClassKey,
                    };
                    classSettingAddDataModels.Add(classSettingAddDataModel);
                }
                List<Student> students = await studentRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && (x.CampusId == token.CampusID || token.CampusID == 0)
                    && x.Status == (byte)StudentStatus.Student && classSettings.Select(y => y.Id).Contains(x.ClassSettingId));
                List<StudentsViewModel> studentViewModels = new List<StudentsViewModel>();
                foreach (Student student in students)
                {
                    ClassSetting classSetting = await classSettingRepository.GetAsync(student.ClassSettingId);
                    StudentsViewModel studentsViewModel = new StudentsViewModel
                    {
                        Id = student.Id,
                        StudentName = student.StudentName,
                        ClassName = classSetting != null ? classNameRepository.Get(classSetting.ClassNameId).Name : null,
                        ClassRoll = student.ClassRoll,
                        ClassSettingId = student.ClassSettingId
                    };
                    studentViewModels.Add(studentsViewModel);
                };
                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                employees = employees.FindAll(x => x.InstituteId == token.InstituteID &&
                (x.CampusId == token.CampusID || token.CampusID == 0) && x.Status == (byte)EmployeeStatus.Approved);

                response.ResponseObj = new
                {
                    studentLeaveApplicationes,
                    employees,
                    students = studentViewModels,
                    lstClass = classSettingAddDataModels,
                    studentLeaveApplicationSettings,
                    institute = instituteDetailsViewModel
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
