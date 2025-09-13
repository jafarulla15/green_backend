using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeLeaveApplicationSettingBLL
    {
        private readonly IRepository<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettingRepository;
        private readonly IRepository<Employee> employeeRepository;

        public EmployeeLeaveApplicationSettingBLL(IRepository<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettingRepository,
            IRepository<Employee> employeeRepository)
        {
            this.employeeLeaveApplicationSettingRepository = employeeLeaveApplicationSettingRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeLeaveApplicationSetting(EmployeeLeaveApplicationSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeLeaveApplicationSetting>
                    (await employeeLeaveApplicationSettingRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeLeaveApplicationSetting employeeLeaveApplicationSetting = new EmployeeLeaveApplicationSetting();
                employeeLeaveApplicationSetting.Id = codeAndId.Id + 1;
                employeeLeaveApplicationSetting.InstituteId = token.InstituteID;
                employeeLeaveApplicationSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeLeaveApplicationSetting.EmployeeLeaveApplicationSettingNo = codeAndId.No;
                employeeLeaveApplicationSetting.ClassGroupId = model.ClassGroupId;
                employeeLeaveApplicationSetting.EmployeeId = model.EmployeeId;
                employeeLeaveApplicationSetting.Status = (byte)LeaveApplicationSettingStatus.Saved;
                HistoryDetector.DetectChangesOnRowAction<EmployeeLeaveApplicationSetting>("Create", employeeLeaveApplicationSetting, token);
                EmployeeLeaveApplicationSetting result = await employeeLeaveApplicationSettingRepository.AddAsync(employeeLeaveApplicationSetting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Leave Application Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Leave Application Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeLeaveApplicationSetting(EmployeeLeaveApplicationSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                EmployeeLeaveApplicationSetting employeeLeaveApplicationSetting = await employeeLeaveApplicationSettingRepository.GetAsync(model.Id);
                var oldemployeeLeaveApplicationSetting = HistoryDetector.CloneObject<EmployeeLeaveApplicationSetting>(employeeLeaveApplicationSetting);
                if (employeeLeaveApplicationSetting != null)
                {
                    bool isChanges = false;
                    employeeLeaveApplicationSetting.Status = model.Status > 0 ? (byte)model.Status : employeeLeaveApplicationSetting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (employeeLeaveApplicationSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeLeaveApplicationSetting>(model.ActionName, employeeLeaveApplicationSetting, token);
                    }
                    else
                    {
                        employeeLeaveApplicationSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        employeeLeaveApplicationSetting.ClassGroupId = model.ClassGroupId;
                        employeeLeaveApplicationSetting.EmployeeId = model.EmployeeId;
                        HistoryDetector.ObjectChangeDetector<EmployeeLeaveApplicationSetting>
                            (oldemployeeLeaveApplicationSetting, employeeLeaveApplicationSetting, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        EmployeeLeaveApplicationSetting result = await employeeLeaveApplicationSettingRepository.UpdateAsync(employeeLeaveApplicationSetting);
                        response.ResponseObj = await GetTableData(result, accessToken);
                        response.Message = AppHelper.GetResponseMessage<EmployeeLeaveApplicationSetting>(model.ActionName);
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Employee Leave Application Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeLeaveApplicationSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeLeaveApplicationSetting employeeLeaveApplicationSetting = await employeeLeaveApplicationSettingRepository.GetAsync(id);
                    if (employeeLeaveApplicationSetting != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeLeaveApplicationSetting>(employeeLeaveApplicationSetting))
                        {
                            await employeeLeaveApplicationSettingRepository.DeleteAsync(employeeLeaveApplicationSetting);
                            response.Message = "Employee Leave Application Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeLeaveApplicationSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Employee Leave Application Setting";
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
        public async Task<ResponseMessage> SearchEmployeeLeaveApplicationSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeLeaveApplicationSetting employeeLeaveApplicationSetting = await employeeLeaveApplicationSettingRepository.GetAsync(id);
                    if (employeeLeaveApplicationSetting != null && DataController.IsReturnable(employeeLeaveApplicationSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeLeaveApplicationSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettings =
                        await DataController.GetDataList<EmployeeLeaveApplicationSetting>(token);
                    if (employeeLeaveApplicationSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeLeaveApplicationSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Leave Application Setting";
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

        public async Task<ResponseMessage> searchEmployeeLeaveApplicationSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettings, long count) = await TableDataProvider.GetTableData2<EmployeeLeaveApplicationSetting>(request.Content, token);
                List<EmployeeLeaveApplicationSettingDetailsViewModel> employeeLeaveApplicationSettingDetailsViewModels = new List<EmployeeLeaveApplicationSettingDetailsViewModel>();
                if (employeeLeaveApplicationSettings.Count > 0)
                {
                    foreach (EmployeeLeaveApplicationSetting employeeLeaveApplicationSetting in employeeLeaveApplicationSettings)
                    {
                        employeeLeaveApplicationSettingDetailsViewModels.Add(await GetTableData(employeeLeaveApplicationSetting, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeLeaveApplicationSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<LeaveApplicationSettingStatus, EmployeeLeaveApplicationSetting>(request.Content, "Status", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<EmployeeLeaveApplicationSettingDetailsViewModel> GetTableData(EmployeeLeaveApplicationSetting employeeLeaveApplicationSetting, string accessToken)
        {
            EmployeeLeaveApplicationSettingDetailsViewModel employeeLeaveApplicationSettingDetailsViewModel = new EmployeeLeaveApplicationSettingDetailsViewModel
            {
                Id = employeeLeaveApplicationSetting.Id,
                EmployeeLeaveApplicationSettingNo = employeeLeaveApplicationSetting.EmployeeLeaveApplicationSettingNo,
                EmployeeName = employeeRepository.Get(employeeLeaveApplicationSetting.EmployeeId).EmployeeName,
                Status = employeeLeaveApplicationSetting.Status,
                StatusName = Formater.GetEnumValueDescription<LeaveApplicationSettingStatus>(employeeLeaveApplicationSetting.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeLeaveApplicationSetting),
                CreatedBy = employeeLeaveApplicationSetting.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(employeeLeaveApplicationSetting.ActionHistory)
            };
            long[] groups = JsonConvert.DeserializeObject<long[]>(employeeLeaveApplicationSetting.ClassGroupId);
            string name = "";
            List<ClassGroup> lstClassGroups = await ApiHelper.ApiPostAsync<List<ClassGroup>>("0", "ClassGroup/search", accessToken);
            foreach (var group in groups)
            {
                name += lstClassGroups.Find(x => x.Id == group).GroupName + ", ";
            }
            string groupName = name.Substring(0, name.Length - 2);
            employeeLeaveApplicationSettingDetailsViewModel.ClassGroupName = groupName;

            return employeeLeaveApplicationSettingDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeLeaveApplicationSetting employeeLeaveApplicationSetting = await employeeLeaveApplicationSettingRepository.GetAsync(id);

                    if (employeeLeaveApplicationSetting != null)
                    {
                        EmployeeLeaveApplicationSettingDetailsViewModel employeeLeaveApplicationSettingDetailsViewModel = new EmployeeLeaveApplicationSettingDetailsViewModel
                        {
                            Id = employeeLeaveApplicationSetting.Id,
                            EmployeeLeaveApplicationSettingNo = employeeLeaveApplicationSetting.EmployeeLeaveApplicationSettingNo,
                            EmployeeName = employeeRepository.Get(employeeLeaveApplicationSetting.EmployeeId).EmployeeName,
                            Status = employeeLeaveApplicationSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<LeaveApplicationSettingStatus>(employeeLeaveApplicationSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeLeaveApplicationSetting),
                            CreatedBy = employeeLeaveApplicationSetting.ObjActionHistory.CreatedBy,
                            Actions = HistoryDetector.GetActionPerformer(employeeLeaveApplicationSetting.ActionHistory),
                            ActionHistory = await HistoryDetector.GetHistory(employeeLeaveApplicationSetting.ActionHistory, accessToken)
                        };
                        long[] groups = JsonConvert.DeserializeObject<long[]>(employeeLeaveApplicationSetting.ClassGroupId);
                        string name = "";
                        List<ClassGroup> lstClassGroups = await ApiHelper.ApiPostAsync<List<ClassGroup>>("0", "ClassGroup/search", accessToken);
                        foreach (var group in groups)
                        {
                            name += lstClassGroups.Find(x => x.Id == group).GroupName + ", ";
                        }
                        string groupName = name.Substring(0, name.Length - 2);
                        employeeLeaveApplicationSettingDetailsViewModel.ClassGroupName = groupName;
                        response.ResponseObj = employeeLeaveApplicationSettingDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Leave Application Setting";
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
                List<EmployeeLeaveApplicationSetting> employeeLeaveApplicationSettinges =
                    await DataController.GetDataList<EmployeeLeaveApplicationSetting>(token);

                List<ClassGroup> classGroups = await ApiHelper.ApiPostAsync<List<ClassGroup>>("0", "ClassGroup/search", accessToken);

                List<Employee> employees = await employeeRepository.FilterListAsync(x =>
                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID) || (x.InstituteId == token.InstituteID && x.CampusId == 0))
                && x.Status == (byte)EmployeeStatus.Approved);

                response.ResponseObj = new { employeeLeaveApplicationSettinges, employees, classGroups };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
