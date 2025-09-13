using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeAcquiredLeaveSettingBLL
    {
        private readonly IRepository<EmployeeAcquiredLeaveSetting> employeeAcquiredLeaveSettingRepository;
        private readonly IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository;

        public EmployeeAcquiredLeaveSettingBLL(IRepository<EmployeeAcquiredLeaveSetting> employeeAcquiredLeaveSettingRepository,
            IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository)
        {
            this.employeeAcquiredLeaveSettingRepository = employeeAcquiredLeaveSettingRepository;
            this.employeeAcquiredLeaveNameRepository = employeeAcquiredLeaveNameRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAcquiredLeaveSetting(EmployeeAcquiredLeaveSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAcquiredLeaveSetting>
                    (await employeeAcquiredLeaveSettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting = new EmployeeAcquiredLeaveSetting();
                employeeAcquiredLeaveSetting.Id = codeAndId.Id + 1;
                employeeAcquiredLeaveSetting.InstituteId = token.InstituteID;
                employeeAcquiredLeaveSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                employeeAcquiredLeaveSetting.EmployeeAcquiredLeaveSettingNo = codeAndId.No;
                employeeAcquiredLeaveSetting.LeaveNameId = model.LeaveNameId;
                employeeAcquiredLeaveSetting.ApplicableTypeId = model.ApplicableTypeId;
                employeeAcquiredLeaveSetting.AllocatedLeave = model.AllocatedLeave;
                employeeAcquiredLeaveSetting.ValidFrom = model.ValidFrom;
                employeeAcquiredLeaveSetting.ValidTo = model.ValidTo;
                employeeAcquiredLeaveSetting.Status = (byte)Status.Active;
                (employeeAcquiredLeaveSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeAcquiredLeaveSetting>("Create", employeeAcquiredLeaveSetting, token);
                EmployeeAcquiredLeaveSetting result = await employeeAcquiredLeaveSettingRepository.AddAsync(employeeAcquiredLeaveSetting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Acquired Leave Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Acquired Leave Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeAcquiredLeaveSetting(EmployeeAcquiredLeaveSettingViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting = await employeeAcquiredLeaveSettingRepository.GetAsync((long)model.Id);
                EmployeeAcquiredLeaveSetting oldEmployeeAcquiredLeaveSetting = HistoryDetector.CloneObject<EmployeeAcquiredLeaveSetting>(employeeAcquiredLeaveSetting);
                if (employeeAcquiredLeaveSetting != null)
                {
                    bool isChanges = false;
                    employeeAcquiredLeaveSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    employeeAcquiredLeaveSetting.LeaveNameId = model.LeaveNameId;
                    employeeAcquiredLeaveSetting.ApplicableTypeId = model.ApplicableTypeId;
                    employeeAcquiredLeaveSetting.AllocatedLeave = model.AllocatedLeave;
                    employeeAcquiredLeaveSetting.ValidFrom = model.ValidFrom;
                    employeeAcquiredLeaveSetting.ValidTo = model.ValidTo;
                    HistoryDetector.ObjectChangeDetector<EmployeeAcquiredLeaveSetting>
                        (oldEmployeeAcquiredLeaveSetting, employeeAcquiredLeaveSetting, token, out isChanges);
                    if (isChanges)
                    {
                        EmployeeAcquiredLeaveSetting result = await employeeAcquiredLeaveSettingRepository.UpdateAsync(employeeAcquiredLeaveSetting);
                        response.ResponseObj = result;
                        response.Message = "Employee Acquired Leave Setting Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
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
                response.Message = "Failed To Update Employee Acquired Leave Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeAcquiredLeaveSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting =
                        await employeeAcquiredLeaveSettingRepository.GetAsync(id);
                    if (employeeAcquiredLeaveSetting != null && DataController.IsReturnable(employeeAcquiredLeaveSetting, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeAcquiredLeaveSetting, "LeaveSettingId"))
                        {
                            await employeeAcquiredLeaveSettingRepository.DeleteAsync(employeeAcquiredLeaveSetting);
                            response.Message = "Employee Acquired Leave Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeAcquiredLeaveSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Employee Acquired Leave Setting";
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
        public async Task<ResponseMessage> SearchEmployeeAcquiredLeaveSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting = await employeeAcquiredLeaveSettingRepository.GetAsync(id);
                    if (employeeAcquiredLeaveSetting != null && DataController.IsReturnable(employeeAcquiredLeaveSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAcquiredLeaveSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeAcquiredLeaveSetting> employeeAcquiredLeaveSettings = await employeeAcquiredLeaveSettingRepository
                        .FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                    if (employeeAcquiredLeaveSettings != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeAcquiredLeaveSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Acquired Leave Setting";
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

        public async Task<ResponseMessage> searchEmployeeAcquiredLeaveSettingForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeAcquiredLeaveSetting> employeeAcquiredLeaveSettings, long count) = await TableDataProvider.GetTableData2<EmployeeAcquiredLeaveSetting>(request.Content, token);
                List<EmployeeAcquiredLeaveSettingDetailsViewModel> employeeAcquiredLeaveSettingDetailsViewModels = new List<EmployeeAcquiredLeaveSettingDetailsViewModel>();

                if (employeeAcquiredLeaveSettings.Count > 0)
                {
                    foreach (EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting in employeeAcquiredLeaveSettings)
                    {
                        EmployeeAcquiredLeaveSettingDetailsViewModel employeeAcquiredLeaveSettingDetailsViewModel = new EmployeeAcquiredLeaveSettingDetailsViewModel
                        {
                            Id = employeeAcquiredLeaveSetting.Id,
                            AcquiredLeaveSettingNo = employeeAcquiredLeaveSetting.EmployeeAcquiredLeaveSettingNo,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeAcquiredLeaveSetting.ApplicableTypeId),
                            LeaveName = employeeAcquiredLeaveNameRepository.Get(employeeAcquiredLeaveSetting.LeaveNameId).Name,
                            AllocatedLeave = employeeAcquiredLeaveSetting.AllocatedLeave,
                            ValidFromString = Formater.FormatDateddMMyyyy(employeeAcquiredLeaveSetting.ValidFrom),
                            ValidToString = Formater.FormatDateddMMyyyy(employeeAcquiredLeaveSetting.ValidTo),
                            InstituteId = employeeAcquiredLeaveSetting.InstituteId,
                            CampusId = employeeAcquiredLeaveSetting.CampusId,
                            Status = employeeAcquiredLeaveSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAcquiredLeaveSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(employeeAcquiredLeaveSetting, "LeaveSettingId")
                        };
                        employeeAcquiredLeaveSettingDetailsViewModels.Add(employeeAcquiredLeaveSettingDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = employeeAcquiredLeaveSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeAcquiredLeaveSetting>(request.Content, "Status", token),
                    leaveNameOptions = TableDataProvider.GetReferenceTableValueAndId<EmployeeAcquiredLeaveName,
                        EmployeeAcquiredLeaveSetting>(request.Content, "LeaveNameId", "Name", token),
                    applicableTypeVal = TableDataProvider.GetAllStatusWithValue<ApplicableType, EmployeeAcquiredLeaveSetting>(request.Content, "ApplicableTypeId", token),
                };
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
                if (id > 0)
                {
                    EmployeeAcquiredLeaveSetting employeeAcquiredLeaveSetting = await employeeAcquiredLeaveSettingRepository.GetAsync(id);

                    if (employeeAcquiredLeaveSetting != null)
                    {
                        EmployeeAcquiredLeaveSettingDetailsViewModel employeeAcquiredLeaveSettingDetailsViewModel = new EmployeeAcquiredLeaveSettingDetailsViewModel
                        {
                            AcquiredLeaveSettingNo = employeeAcquiredLeaveSetting.EmployeeAcquiredLeaveSettingNo,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(employeeAcquiredLeaveSetting.ApplicableTypeId),
                            LeaveName = employeeAcquiredLeaveNameRepository.Get(employeeAcquiredLeaveSetting.LeaveNameId).Name,
                            AllocatedLeave = employeeAcquiredLeaveSetting.AllocatedLeave,
                            ValidFromString = Formater.FormatDateddMMyyyy(employeeAcquiredLeaveSetting.ValidFrom),
                            ValidToString = Formater.FormatDateddMMyyyy(employeeAcquiredLeaveSetting.ValidTo),
                            ActionHistory = await HistoryDetector.GetHistory(employeeAcquiredLeaveSetting.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(employeeAcquiredLeaveSetting.Status)
                        };
                        response.ResponseObj = employeeAcquiredLeaveSettingDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Employee Acquired Leave Setting";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> AddData(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var aquiredLeaveNames = await DataController.GetActiveDataListAsync<EmployeeAcquiredLeaveName>(token);
                response.ResponseObj = aquiredLeaveNames;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
