using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Expense.Common;
using Newtonsoft.Json;

namespace Expense.BLL
{
    public class FixedExpenseSettingBLL
    {
        private readonly IRepository<FixedExpenseSetting> fixedExpenseSettingRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<ServiceProviders> serviceProviderRepository;
        AuditLog auditLog = new AuditLog();
        public FixedExpenseSettingBLL(IRepository<FixedExpenseSetting> fixedExpenseSettingRepository,
            IRepository<ExpenseHead> expenseHeadRepository, IRepository<ServiceProviders> serviceProviderRepository)
        {
            this.fixedExpenseSettingRepository = fixedExpenseSettingRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.serviceProviderRepository = serviceProviderRepository;
        }
        public async Task<ResponseMessage> CreateFixedExpenseSetting(FixedExpenseSettingViewModel model,
            UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<FixedExpenseSetting>
                    (await fixedExpenseSettingRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                FixedExpenseSetting fixedExpenseSetting = new FixedExpenseSetting();
                fixedExpenseSetting.Id = codeAndId.Id + 1;
                fixedExpenseSetting.InstituteId = token.InstituteID;
                fixedExpenseSetting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                fixedExpenseSetting.FixedExpenseSettingNo = codeAndId.No;
                fixedExpenseSetting.ServiceProviderId = model.ServiceProviderId;
                fixedExpenseSetting.PayableType = model.PayableType;
                fixedExpenseSetting.Amount = model.Amount;
                fixedExpenseSetting.ExpenseHeadId = model.ExpenseHeadId;
                fixedExpenseSetting.Note = model.Note;
                fixedExpenseSetting.ValidFrom = model.ValidFrom;
                fixedExpenseSetting.ValidTo = model.ValidTo;
                fixedExpenseSetting.Status = (byte)Status.Active;
                (fixedExpenseSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<FixedExpenseSetting>("Create", fixedExpenseSetting, token);
                FixedExpenseSetting result = await fixedExpenseSettingRepository.AddAsync(fixedExpenseSetting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Fixed Expense Setting:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Fixed Expense Created Successfully With ID: " + result.FixedExpenseSettingNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Fixed Expense";
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateFixedExpenseSetting(FixedExpenseSetting data,
            UserAuthorization token, HttpRequest httpRequest)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                FixedExpenseSetting fixedExpenseSetting = await fixedExpenseSettingRepository.GetAsync(data.Id);
                FixedExpenseSetting oldFixedExpenseSetting = HistoryDetector.CloneObject<FixedExpenseSetting>(fixedExpenseSetting);
                if (fixedExpenseSetting != null)
                {
                    bool isChanges = false;
                    fixedExpenseSetting.CampusId = data.CampusId > 0 ? data.CampusId : token.CampusID;
                    fixedExpenseSetting.Note = data.Note;
                    fixedExpenseSetting.ServiceProviderId = data.ServiceProviderId;
                    fixedExpenseSetting.ValidFrom = data.ValidFrom;
                    fixedExpenseSetting.ValidTo = data.ValidTo;
                    fixedExpenseSetting.ExpenseHeadId = data.ExpenseHeadId;
                    fixedExpenseSetting.Amount = data.Amount;
                    fixedExpenseSetting.PayableType = data.PayableType;

                    HistoryDetector.ObjectChangeDetector<FixedExpenseSetting>
                        (oldFixedExpenseSetting, fixedExpenseSetting, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        FixedExpenseSetting result = await fixedExpenseSettingRepository.UpdateAsync(fixedExpenseSetting);
                        if (result != null)
                        {
                            response.ResponseObj = result;
                            auditLog.Result = "Success";
                            response.Message = "Fixed Expense Updated Successfully With ID: " + result.FixedExpenseSettingNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Fixed Expense";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Updated Fixed Expense";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchFixedExpenseSettingForTable(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<FixedExpenseSetting> fixedExpenseSettings, long count) = await TableDataProvider.GetTableData2<FixedExpenseSetting>(request.Content, token);
                List<FixedExpenseSettingDetailsViewModel> fixedExpenseSettingDetailsViewModels = new List<FixedExpenseSettingDetailsViewModel>();

                foreach (FixedExpenseSetting fixedExpenseSetting in fixedExpenseSettings)
                {
                    FixedExpenseSettingDetailsViewModel fixedExpenseSettingDetailsViewModel = new FixedExpenseSettingDetailsViewModel
                    {
                        Id = fixedExpenseSetting.Id,
                        FixedExpenseSettingId = fixedExpenseSetting.Id,
                        FixedExpenseSettingNo = fixedExpenseSetting.FixedExpenseSettingNo,
                        PayableTypeName = Formater.GetEnumValueDescription<ApplicableType>(fixedExpenseSetting.PayableType),
                        ServiceProviderName = serviceProviderRepository.Get(fixedExpenseSetting.ServiceProviderId).ServiceProviderName,
                        Amount = fixedExpenseSetting.Amount,
                        ValidFrom = fixedExpenseSetting.ValidFrom,
                        ValidTo = fixedExpenseSetting.ValidTo,
                        ValidFromString = Formater.FormatDateddMMyyyy(fixedExpenseSetting.ValidFrom),
                        ValidToString = fixedExpenseSetting.ValidTo != null ? Formater.FormatDateddMMyyyy(fixedExpenseSetting.ValidTo) : "Continuing",
                        ExpenseHeadName = expenseHeadRepository.Get(fixedExpenseSetting.ExpenseHeadId).Name,
                        InstituteId = fixedExpenseSetting.InstituteId,
                        CampusId = fixedExpenseSetting.CampusId,
                        Status = fixedExpenseSetting.Status,
                        StatusName = Formater.GetEnumValueDescription<Status>(fixedExpenseSetting.Status),
                        IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(fixedExpenseSetting),
                    };
                    //var parentExpenseHeads = generalExpenseBLL.GetExpenseHeads();
                    //ExpenseHead expenseHead = parentExpenseHeads.Where(e => e.Id == fixedExpenseSetting.ExpenseHead).FirstOrDefault();
                    //if (expenseHead != null)
                    //{
                    //    while (0 < expenseHead.ParentId)
                    //    {
                    //        ExpenseHead parentExpenseHead = parentExpenseHeads.Where(e => e.Id == expenseHead.ParentId).FirstOrDefault();
                    //        if (parentExpenseHead != null)
                    //        {
                    //            expenseHead.Name = parentExpenseHead.Name + " > " + expenseHead.Name;
                    //            expenseHead.ParentId = parentExpenseHead.ParentId;
                    //        }
                    //    }
                    //    fixedExpenseSettingViewModel.ExpenseHeadName = expenseHead.Name;
                    //}
                    //else
                    //{
                    //    fixedExpenseSettingViewModel.ExpenseHeadName = null;
                    //}
                    fixedExpenseSettingDetailsViewModels.Add(fixedExpenseSettingDetailsViewModel);
                }
                response.ResponseObj = new
                {
                    data = fixedExpenseSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, FixedExpenseSetting>(request.Content, "Status", token),
                    expenseHeadOptions = TableDataProvider.GetReferenceTableValueAndId<ExpenseHead, FixedExpenseSetting>(
                            request.Content, "ExpenseHeadId", "Name", token),
                    paymentTypeOptions = TableDataProvider.GetAllStatusWithValue<ApplicableType, FixedExpenseSetting>(request.Content, "PayableType", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteFixedExpenseSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FixedExpenseSetting fixedExpenseSetting = await fixedExpenseSettingRepository.GetAsync(id);
                    fixedExpenseSetting = await fixedExpenseSettingRepository.DeleteAsync(fixedExpenseSetting);
                    if (fixedExpenseSetting != null && DataController.IsReturnable(fixedExpenseSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fixedExpenseSetting;
                        auditLog.Action = "Fixed Expense Setting:Delete record with id " + fixedExpenseSetting.Id;
                        auditLog.Result = "Success";
                        response.Message = "Deleted Successfully with id: " + fixedExpenseSetting.FixedExpenseSettingNo;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + fixedExpenseSetting.FixedExpenseSettingNo;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchFixedExpenseSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    FixedExpenseSetting fixedExpenseSetting = await fixedExpenseSettingRepository.GetAsync(id);
                    if (fixedExpenseSetting != null && DataController.IsReturnable(fixedExpenseSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fixedExpenseSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<FixedExpenseSetting> fixedExpenseSettings = await DataController.GetDataList<FixedExpenseSetting>(token);
                    if (fixedExpenseSettings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = fixedExpenseSettings;
                    }
                    else
                    {
                        response.Message = "Not found any Fixed Expense Setting";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    FixedExpenseSetting fixedExpenseSetting = await fixedExpenseSettingRepository.GetAsync(id);
                    if (fixedExpenseSetting != null)
                    {
                        FixedExpenseSettingDetailsViewModel fixedExpenseSettingDetailsViewModel = new FixedExpenseSettingDetailsViewModel
                        {
                            FixedExpenseSettingId = fixedExpenseSetting.Id,
                            FixedExpenseSettingNo = fixedExpenseSetting.FixedExpenseSettingNo,
                            ValidFromString = Formater.FormatDateddMMyyyy(fixedExpenseSetting.ValidFrom),
                            ValidToString = fixedExpenseSetting.ValidTo != null ? Formater.FormatDateddMMyyyy(fixedExpenseSetting.ValidTo) : "Continuing",
                            ServiceProviderId = fixedExpenseSetting.ServiceProviderId,
                            PayableTypeName = Formater.GetEnumValueDescription<ApplicableType>(fixedExpenseSetting.PayableType),
                            ServiceProviderName = serviceProviderRepository.Get(fixedExpenseSetting.ServiceProviderId).ServiceProviderName,
                            ExpenseHeadName = expenseHeadRepository.Get(fixedExpenseSetting.ExpenseHeadId).Name,
                            Note = fixedExpenseSetting.Note,
                            Amount = fixedExpenseSetting.Amount,
                            ActionHistory = await HistoryDetector.GetHistory(fixedExpenseSetting.ActionHistory, accessToken),
                            Status = fixedExpenseSetting.Status,
                            StatusName = Formater.GetEnumValueDescription<FeeCollectionStatus>(fixedExpenseSetting.Status)
                        };
                        response.ResponseObj = fixedExpenseSettingDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Fixed Expense Setting";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Fixed Expense Setting:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
           ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<ExpenseHead> heads = await DataController.GetActiveDataListAsync<ExpenseHead>(token);
                List<ExpenseHead> expenseHeads = heads.FindAll(x => x.ExpenseTypeId == (byte)ExpenseType.FixedExpense);
                List<ServiceProviders> serviceProviders = await serviceProviderRepository.GetAsync();
                if (expenseHeads != null && serviceProviders != null)
                {
                    response.ResponseObj = new { expenseHeads = expenseHeads, serviceProviders = serviceProviders };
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
