using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeProvidentFundSettingBLL
    {
        private readonly IRepository<EmployeeProvidentFundSetting> empProvidentFundSettingRepository;
        private readonly IRepository<EmployeeProvidentFundName> empProvidentFundNameRepository;

        public EmployeeProvidentFundSettingBLL(IRepository<EmployeeProvidentFundSetting> empProvidentFundSettingRepository,
            IRepository<EmployeeProvidentFundName> empProvidentFundNameRepository)
        {
            this.empProvidentFundSettingRepository = empProvidentFundSettingRepository;
            this.empProvidentFundNameRepository = empProvidentFundNameRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeProvidentFundSetting(EmployeeProvidentFundSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeProvidentFundSetting>
                    (await empProvidentFundSettingRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                EmployeeProvidentFundSetting empProvidentFundSetting = new EmployeeProvidentFundSetting();
                empProvidentFundSetting.Id = codeAndId.Id + 1;
                empProvidentFundSetting.InstituteId = token.InstituteID;
                empProvidentFundSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                empProvidentFundSetting.EmployeeProvidentFundSettingNo = codeAndId.No;
                empProvidentFundSetting.ProvidentFundNameId = model.ProvidentFundNameId;
                empProvidentFundSetting.ApplicableTypeId = model.ApplicableTypeId;
                empProvidentFundSetting.IsBasicSalary = model.IsBasicSalary;
                empProvidentFundSetting.IsPercentage = model.IsPercentage;
                empProvidentFundSetting.SalaryRangeFrom = model.SalaryRangeFrom;
                empProvidentFundSetting.SalaryRangeTo = model.SalaryRangeTo;
                empProvidentFundSetting.ValidFrom = model.ValidFrom;
                empProvidentFundSetting.ValidTo = model.ValidTo;
                empProvidentFundSetting.EmployeeAmount = model.EmployeeAmount;
                empProvidentFundSetting.InstituteAmount = model.InstituteAmount;
                empProvidentFundSetting.Status = (byte)Status.Active;
                HistoryDetector.DetectChangesOnRowAction<EmployeeProvidentFundSetting>("Create", empProvidentFundSetting, token);
                EmployeeProvidentFundSetting result = await empProvidentFundSettingRepository.AddAsync(empProvidentFundSetting);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Employee Provident Fund Setting Created Successfully";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Provident Fund Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeProvidentFundSetting(EmployeeProvidentFundSettingViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                EmployeeProvidentFundSetting empProvidentFundSetting = await empProvidentFundSettingRepository.GetAsync((long)model.Id);
                if (empProvidentFundSetting != null)
                {
                    bool isChanges = false;
                    var oldEmployeeProvidentFundSetting = HistoryDetector.CloneObject<EmployeeProvidentFundSetting>
                     (empProvidentFundSetting);

                    empProvidentFundSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    empProvidentFundSetting.ProvidentFundNameId = model.ProvidentFundNameId;
                    empProvidentFundSetting.ApplicableTypeId = model.ApplicableTypeId;
                    empProvidentFundSetting.IsBasicSalary = model.IsBasicSalary;
                    empProvidentFundSetting.IsPercentage = model.IsPercentage;
                    empProvidentFundSetting.SalaryRangeFrom = model.SalaryRangeFrom;
                    empProvidentFundSetting.SalaryRangeTo = model.SalaryRangeTo;
                    empProvidentFundSetting.ValidFrom = model.ValidFrom;
                    empProvidentFundSetting.ValidTo = model.ValidTo;
                    empProvidentFundSetting.EmployeeAmount = model.EmployeeAmount;
                    empProvidentFundSetting.InstituteAmount = model.InstituteAmount;


                    HistoryDetector.ObjectChangeDetector<EmployeeProvidentFundSetting>
                        (oldEmployeeProvidentFundSetting, empProvidentFundSetting, token, out isChanges);
                    if (isChanges)
                    {
                        EmployeeProvidentFundSetting result = await empProvidentFundSettingRepository.UpdateAsync(empProvidentFundSetting);
                        response.ResponseObj = result;
                        response.Message = "Employee Provident Fund Setting Updated Successfully";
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
                response.Message = "Failed To Update Employee Provident Fund Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteEmployeeProvidentFundSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeProvidentFundSetting empProvidentFundSetting = await empProvidentFundSettingRepository.GetAsync(id);
                    if (empProvidentFundSetting != null && DataController.IsReturnable(empProvidentFundSetting, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<EmployeeProvidentFundSetting>(empProvidentFundSetting, "ProvidentFundSettingId"))
                        {
                            await empProvidentFundSettingRepository.DeleteAsync(empProvidentFundSetting);
                            response.Message = "Employee Provident Fund Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = empProvidentFundSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Employee Provident Fund Setting";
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
        public async Task<ResponseMessage> SearchEmployeeProvidentFundSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeProvidentFundSetting empProvidentFundSetting = await empProvidentFundSettingRepository.GetAsync(id);
                    if (empProvidentFundSetting != null && DataController.IsReturnable(empProvidentFundSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = empProvidentFundSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<EmployeeProvidentFundSetting> empProvidentFundSettings = await DataController.GetDataList<EmployeeProvidentFundSetting>(token);
                    if (empProvidentFundSettings != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = empProvidentFundSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Employee Provident Fund Setting";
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

        public async Task<ResponseMessage> searchEmployeeProvidentFundSettingForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeProvidentFundSetting> empProvidentFundSettings, long count) = await TableDataProvider.GetTableData2<EmployeeProvidentFundSetting>(request.Content, token);
                List<EmployeeProvidentFundSettingDetailsViewModel> empProvidentFundSettingDetailsViewModels = new List<EmployeeProvidentFundSettingDetailsViewModel>();

                if (empProvidentFundSettings.Count > 0)
                {
                    foreach (EmployeeProvidentFundSetting empProvidentFundSetting in empProvidentFundSettings)
                    {
                        EmployeeProvidentFundSettingDetailsViewModel empProvidentFundSettingDetailsViewModel = new EmployeeProvidentFundSettingDetailsViewModel
                        {
                            Id = empProvidentFundSetting.Id,
                            ProvidentFundSettingNo = empProvidentFundSetting.EmployeeProvidentFundSettingNo,
                            ProvidentFundName = empProvidentFundNameRepository.Get(empProvidentFundSetting.ProvidentFundNameId).ProvidentFundName,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(empProvidentFundSetting.ApplicableTypeId),
                            EmployeeAmount = empProvidentFundSetting.EmployeeAmount,
                            IsBasicSalary = empProvidentFundSetting.IsBasicSalary,
                            IsPercentage = empProvidentFundSetting.IsPercentage,
                            InstituteAmount = empProvidentFundSetting.InstituteAmount,
                            Validity = Formater.FormatDateddMMyyyy(empProvidentFundSetting.ValidFrom) + " - " +
                                (empProvidentFundSetting.ValidTo != null ? Formater.FormatDateddMMyyyy(empProvidentFundSetting.ValidTo) : "Continuing"),
                            ValidFromString = Formater.FormatDateddMMyyyy(empProvidentFundSetting.ValidFrom),
                            ValidToString = empProvidentFundSetting.ValidTo != null ? Formater.FormatDateddMMyyyy(empProvidentFundSetting.ValidTo) : "Continuing",
                            ValidFrom = empProvidentFundSetting.ValidFrom,
                            ValidTo = empProvidentFundSetting.ValidTo,
                            InstituteId = empProvidentFundSetting.InstituteId,
                            CampusId = empProvidentFundSetting.CampusId,
                            Status = empProvidentFundSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(empProvidentFundSetting.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(empProvidentFundSetting, "ProvidentFundSettingId")
                        };
                        empProvidentFundSettingDetailsViewModels.Add(empProvidentFundSettingDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = empProvidentFundSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, EmployeeProvidentFundSetting>(request.Content, "Status", token),
                    applicableTypeVal = TableDataProvider.GetAllStatusWithValue<ApplicableType, EmployeeProvidentFundSetting>(request.Content, "ApplicableTypeId", token),
                    fundNameOptions = TableDataProvider.GetReferenceTableValueAndId<EmployeeProvidentFundName, EmployeeProvidentFundSetting>(
                            request.Content, "ProvidentFundNameId", "ProvidentFundName", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accesToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    EmployeeProvidentFundSetting empProvidentFundSetting = await empProvidentFundSettingRepository.GetAsync(id);

                    if (empProvidentFundSetting != null)
                    {
                        EmployeeProvidentFundSettingDetailsViewModel empProvidentFundSettingViewModel = new EmployeeProvidentFundSettingDetailsViewModel
                        {
                            Id = empProvidentFundSetting.Id,
                            ProvidentFundSettingNo = empProvidentFundSetting.EmployeeProvidentFundSettingNo,
                            ProvidentFundName = empProvidentFundNameRepository.Get(empProvidentFundSetting.ProvidentFundNameId).ProvidentFundName,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(empProvidentFundSetting.ApplicableTypeId),
                            ValidFromString = Formater.FormatDateddMMyyyy(empProvidentFundSetting.ValidFrom),
                            ValidToString = empProvidentFundSetting.ValidTo != null ? Formater.FormatDateddMMyyyy(empProvidentFundSetting.ValidTo) : "Continuing",
                            IsBasicSalary = empProvidentFundSetting.IsBasicSalary,
                            IsPercentage = empProvidentFundSetting.IsPercentage,
                            SalaryRangeFrom = empProvidentFundSetting.SalaryRangeFrom,
                            SalaryRangeTo = empProvidentFundSetting.SalaryRangeTo,
                            EmployeeAmount = empProvidentFundSetting.EmployeeAmount,
                            InstituteAmount = empProvidentFundSetting.InstituteAmount,
                            StatusName = Formater.GetEnumValueDescription<Status>(empProvidentFundSetting.Status),
                            ActionHistory = await HistoryDetector.GetHistory(empProvidentFundSetting.ActionHistory, accesToken)
                        };
                        response.ResponseObj = empProvidentFundSettingViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Employee Provident Fund Setting";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
