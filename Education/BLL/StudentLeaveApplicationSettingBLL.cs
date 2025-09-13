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
    public class StudentLeaveApplicationSettingBLL
    {
        private readonly IRepository<StudentLeaveApplicationSetting> studentLeaveApplicationSettingRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;
        public StudentLeaveApplicationSettingBLL(IRepository<StudentLeaveApplicationSetting> studentLeaveApplicationSettingRepository,
            IRepository<ClassName> classNameRepository, IRepository<ClassSetting> classSettingRepository)
        {
            this.studentLeaveApplicationSettingRepository = studentLeaveApplicationSettingRepository;
            this.classNameRepository = classNameRepository;
            this.classSettingRepository = classSettingRepository;
        }
        public async Task<ResponseMessage> CreateStudentLeaveApplicationSetting(StudentLeaveApplicationSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<StudentLeaveApplicationSetting>
                    (await studentLeaveApplicationSettingRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId
                    : token.InstituteID, accessToken);
                StudentLeaveApplicationSetting studentLeaveApplicationSetting = new StudentLeaveApplicationSetting();
                studentLeaveApplicationSetting.Id = codeAndId.Id + 1;
                studentLeaveApplicationSetting.InstituteId = token.InstituteID;
                studentLeaveApplicationSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                studentLeaveApplicationSetting.StudentLeaveApplicationSettingNo = codeAndId.No;
                studentLeaveApplicationSetting.ClassSettingId = model.ClassSettingId;
                studentLeaveApplicationSetting.EmployeeId = model.EmployeeId;
                studentLeaveApplicationSetting.Status = (byte)LeaveApplicationSettingStatus.Saved;
                (studentLeaveApplicationSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StudentLeaveApplicationSetting>("Create", studentLeaveApplicationSetting, token);
                StudentLeaveApplicationSetting result = await studentLeaveApplicationSettingRepository.AddAsync(studentLeaveApplicationSetting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Student Leave Application Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Student Leave Application Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateStudentLeaveApplicationSetting(StudentLeaveApplicationSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                StudentLeaveApplicationSetting studentLeaveApplicationSetting = await studentLeaveApplicationSettingRepository.GetAsync(model.Id);
                StudentLeaveApplicationSetting oldstudentLeaveApplicationSetting = HistoryDetector.CloneObject<StudentLeaveApplicationSetting>(studentLeaveApplicationSetting);
                if (studentLeaveApplicationSetting != null)
                {
                    studentLeaveApplicationSetting.Status = model.Status > 0 ? (byte)model.Status : studentLeaveApplicationSetting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (studentLeaveApplicationSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<StudentLeaveApplicationSetting>(model.ActionName,
                            studentLeaveApplicationSetting, token);
                    }
                    else
                    {
                        studentLeaveApplicationSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        studentLeaveApplicationSetting.ClassSettingId = model.ClassSettingId;
                        studentLeaveApplicationSetting.EmployeeId = model.EmployeeId;
                        studentLeaveApplicationSetting = HistoryDetector.ObjectChangeDetector<StudentLeaveApplicationSetting>
                            (oldstudentLeaveApplicationSetting, studentLeaveApplicationSetting, token, out bool isChanges);
                    }
                    StudentLeaveApplicationSetting result = await studentLeaveApplicationSettingRepository.UpdateAsync(studentLeaveApplicationSetting);
                    response.ResponseObj = await GetTableData(result, accessToken);
                    response.Message = AppHelper.GetResponseMessage<StudentLeaveApplicationSetting>(model.ActionName);
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Student Leave Application Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteStudentLeaveApplicationSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    StudentLeaveApplicationSetting studentLeaveApplicationSetting = await studentLeaveApplicationSettingRepository.GetAsync(id);
                    if (studentLeaveApplicationSetting != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<StudentLeaveApplicationSetting>(studentLeaveApplicationSetting))
                        {
                            await studentLeaveApplicationSettingRepository.DeleteAsync(studentLeaveApplicationSetting);
                            response.Message = "Student Leave Application Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = studentLeaveApplicationSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Student Leave Application Setting";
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
        public async Task<ResponseMessage> SearchStudentLeaveApplicationSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    StudentLeaveApplicationSetting studentLeaveApplicationSetting = await studentLeaveApplicationSettingRepository.GetAsync(id);
                    if (studentLeaveApplicationSetting != null && DataController.IsReturnable(studentLeaveApplicationSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentLeaveApplicationSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<StudentLeaveApplicationSetting> studentLeaveApplicationSettings =
                        await DataController.GetDataList<StudentLeaveApplicationSetting>(token);
                    if (studentLeaveApplicationSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = studentLeaveApplicationSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Student Leave Application Setting";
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

        public async Task<ResponseMessage> searchStudentLeaveApplicationSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<StudentLeaveApplicationSetting> studentLeaveApplicationSettings, long count) = await TableDataProvider.GetTableData2<StudentLeaveApplicationSetting>(request.Content, token);
                List<StudentLeaveApplicationSettingDetailsViewModel> studentLeaveApplicationSettingDetailsViewModels = new List<StudentLeaveApplicationSettingDetailsViewModel>();
                if (studentLeaveApplicationSettings.Count > 0)
                {
                    List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                    foreach (StudentLeaveApplicationSetting studentLeaveApplicationSetting in studentLeaveApplicationSettings)
                    {
                        StudentLeaveApplicationSettingDetailsViewModel studentLeaveApplicationSettingDetailsViewModel = new StudentLeaveApplicationSettingDetailsViewModel
                        {
                            Id = studentLeaveApplicationSetting.Id,
                            StudentLeaveApplicationSettingNo = studentLeaveApplicationSetting.StudentLeaveApplicationSettingNo,
                            EmployeeName = employees.Find(x => x.Id == studentLeaveApplicationSetting.EmployeeId).EmployeeName,
                            Status = studentLeaveApplicationSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<LeaveApplicationSettingStatus>(studentLeaveApplicationSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(studentLeaveApplicationSetting),
                            CreatedBy = studentLeaveApplicationSetting.ObjActionHistory.CreatedBy,
                            Actions = HistoryDetector.GetActionPerformer(studentLeaveApplicationSetting.ActionHistory)
                        };
                        long[] classes = JsonConvert.DeserializeObject<long[]>(studentLeaveApplicationSetting.ClassSettingId);
                        string name = "";
                        foreach (var classId in classes)
                        {
                            ClassSetting classSetting = await classSettingRepository.GetAsync(classId);
                            name += classNameRepository.Get(classSetting.ClassNameId).Name + '-' + classSetting.ClassKey + ", ";
                        }
                        string className = name.Substring(0, name.Length - 2);
                        studentLeaveApplicationSettingDetailsViewModel.ClassName = className;

                        studentLeaveApplicationSettingDetailsViewModels.Add(studentLeaveApplicationSettingDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = studentLeaveApplicationSettingDetailsViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<LeaveApplicationSettingStatus, StudentLeaveApplicationSetting>
                        (request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<StudentLeaveApplicationSettingDetailsViewModel> GetTableData(StudentLeaveApplicationSetting studentLeaveApplicationSetting, string accessToken)
        {
            EmployeeViewModel employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(studentLeaveApplicationSetting.EmployeeId.ToString(), "Employee/search", accessToken);

            StudentLeaveApplicationSettingDetailsViewModel studentLeaveApplicationSettingDetailsViewModel = new StudentLeaveApplicationSettingDetailsViewModel
            {
                Id = studentLeaveApplicationSetting.Id,
                StudentLeaveApplicationSettingNo = studentLeaveApplicationSetting.StudentLeaveApplicationSettingNo,
                EmployeeName = employee.EmployeeName,
                Status = studentLeaveApplicationSetting.Status,
                StatusName = Formater.GetEnumValueDescription<LeaveApplicationSettingStatus>(studentLeaveApplicationSetting.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(studentLeaveApplicationSetting),
                CreatedBy = studentLeaveApplicationSetting.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(studentLeaveApplicationSetting.ActionHistory)
            };
            long[] classes = JsonConvert.DeserializeObject<long[]>(studentLeaveApplicationSetting.ClassSettingId);
            string name = "";
            foreach (var classId in classes)
            {
                ClassSetting classSetting = await classSettingRepository.GetAsync(classId);
                name += classNameRepository.Get(classSetting.ClassNameId).Name + '-' + classSetting.ClassKey + ", ";
            }
            string className = name.Substring(0, name.Length - 2);
            studentLeaveApplicationSettingDetailsViewModel.ClassName = className;

            return studentLeaveApplicationSettingDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    StudentLeaveApplicationSetting studentLeaveApplicationSetting = await studentLeaveApplicationSettingRepository.GetAsync(id);

                    if (studentLeaveApplicationSetting != null)
                    {
                        EmployeeViewModel employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(studentLeaveApplicationSetting.EmployeeId.ToString(), "Employee/search", accessToken);

                        StudentLeaveApplicationSettingDetailsViewModel studentLeaveApplicationSettingDetailsViewModel = new StudentLeaveApplicationSettingDetailsViewModel
                        {
                            Id = studentLeaveApplicationSetting.Id,
                            StudentLeaveApplicationSettingNo = studentLeaveApplicationSetting.StudentLeaveApplicationSettingNo,
                            EmployeeName = employee.EmployeeName,
                            Status = studentLeaveApplicationSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<LeaveApplicationSettingStatus>(studentLeaveApplicationSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(studentLeaveApplicationSetting),
                            CreatedBy = studentLeaveApplicationSetting.ObjActionHistory.CreatedBy,
                            Actions = HistoryDetector.GetActionPerformer(studentLeaveApplicationSetting.ActionHistory),
                            ActionHistory = await HistoryDetector.GetHistory(studentLeaveApplicationSetting.ActionHistory, accessToken)
                        };
                        long[] classes = JsonConvert.DeserializeObject<long[]>(studentLeaveApplicationSetting.ClassSettingId);
                        string name = "";
                        foreach (var classId in classes)
                        {
                            ClassSetting classSetting = await classSettingRepository.GetAsync(classId);
                            name += classNameRepository.Get(classSetting.ClassNameId).Name + ", ";
                        }
                        string className = name.Substring(0, name.Length - 2);
                        studentLeaveApplicationSettingDetailsViewModel.ClassName = className;
                        response.ResponseObj = studentLeaveApplicationSettingDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Student Leave Application Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<StudentLeaveApplicationSetting> studentLeaveApplicationSettinges =
                    await DataController.GetDataList<StudentLeaveApplicationSetting>(token);

                StudentLeaveApplicationSetting studentLeaveApplicationSetting = null;
                long.TryParse(requestMessage.Content, out long result);
                if (result > 0)
                    studentLeaveApplicationSetting = studentLeaveApplicationSettinges.FirstOrDefault(x => x.Id == result);

                List<long> classesId = studentLeaveApplicationSettinges.SelectMany(x => x.ObjClassSettingsId).ToList();
                if (studentLeaveApplicationSetting != null)
                    classesId = classesId.Except(studentLeaveApplicationSetting.ObjClassSettingsId).ToList();
                List<ClassSetting> classSettings = await DataController.GetDataListWithExpression<ClassSetting>(x => !classesId.Contains(x.Id)
                    && x.Status == (byte)Status.Active, token);

                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);

                employees = employees.FindAll(x => x.InstituteId == token.InstituteID &&
                (x.CampusId == token.CampusID || token.CampusID == 0) && x.Status == (byte)EmployeeStatus.Approved);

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
                response.ResponseObj = new { studentLeaveApplicationSetting, employees, classSettings = classSettingAddDataModels };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
