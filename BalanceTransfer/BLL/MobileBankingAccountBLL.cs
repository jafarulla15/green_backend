using BalanceTransfer.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace BalanceTransfer.BLL
{
    public class MobileBankingAccountBLL
    {
        private readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
        AuditLog auditLog = new AuditLog();
        public MobileBankingAccountBLL(IRepository<MobileBankingAccount> mobileBankingAccountRepository)
        {
            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
        }
        public async Task<ResponseMessage> CreateMobileBankingAccount(MobileBankingAccountViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<MobileBankingAccount>
                    (await mobileBankingAccountRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                MobileBankingAccount mobileBankingAccount = new MobileBankingAccount();
                mobileBankingAccount.Id = codeAndId.Id + 1;
                mobileBankingAccount.InstituteId = token.InstituteID;
                mobileBankingAccount.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                mobileBankingAccount.MobileBankingAccountNo = codeAndId.No;
                mobileBankingAccount.MobileBankingAccName = model.MobileBankingAccName;
                mobileBankingAccount.MobileBankingMobileNo = model.MobileBankingMobileNo;
                mobileBankingAccount.MobileBankingAccType = model.MobileBankingAccType;
                mobileBankingAccount.MobileBankingType = model.MobileBankingType;
                mobileBankingAccount.Status = (byte)Status.Active;

                (mobileBankingAccount, model.ActionName) = HistoryDetector.DetectChangesOnRowAction
                    <MobileBankingAccount>("Create", mobileBankingAccount, token);
                MobileBankingAccount result = await mobileBankingAccountRepository.AddAsync(mobileBankingAccount);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Mobile Banking Account Created Successfully With ID: " + result.MobileBankingAccountNo;
                    response.StatusCode = (byte)StatusCode.Success;
                    auditLog.Action = "Mobile Banking Account:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Mobile Banking  Account! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateMobileBankingAccount(MobileBankingAccountViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(model.Id);
                MobileBankingAccount oldMobileBankingAccount = HistoryDetector.CloneObject<MobileBankingAccount>(mobileBankingAccount);
                if (mobileBankingAccount != null)
                {
                    mobileBankingAccount.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    mobileBankingAccount.MobileBankingAccName = model.MobileBankingAccName;
                    mobileBankingAccount.MobileBankingMobileNo = model.MobileBankingMobileNo;
                    mobileBankingAccount.MobileBankingAccType = model.MobileBankingAccType;
                    mobileBankingAccount.MobileBankingType = model.MobileBankingType;
                    mobileBankingAccount.Status = (byte)Status.Active;

                    MobileBankingAccount result = null;
                    HistoryDetector.ObjectChangeDetector<MobileBankingAccount>
                        (oldMobileBankingAccount, mobileBankingAccount, token, out bool isChanges, auditLog);
                    if (isChanges)
                    {
                        result = await mobileBankingAccountRepository.UpdateAsync(mobileBankingAccount);
                    }
                    if (result != null)
                    {
                        if (result.Status == (byte)Status.Active && model.OnAction)
                        {
                            response.ResponseObj = result;
                            response.Message = "Mobile Banking Account Activated Successfully With ID: " + result.MobileBankingAccountNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else if (result.Status == (byte)Status.InActive && model.OnAction)
                        {
                            response.ResponseObj = result;
                            response.Message = "Mobile Banking Account Diactivated Successfully With ID: " + result.MobileBankingAccountNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        else
                        {
                            response.ResponseObj = result;
                            response.Message = "Mobile Banking Account Updated Successfull With ID: " + result.MobileBankingAccountNo;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        auditLog.Result = "Success";
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.MobileBankingAccountNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Mobile Banking Account! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> DeleteMobileBankingAccount(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(id);
                    if (mobileBankingAccount != null)
                    {
                        await mobileBankingAccountRepository.DeleteAsync(mobileBankingAccount);
                        response.Message = "Mobile Banking Account Deleted Succesfully with id: " +
                            mobileBankingAccount.MobileBankingAccountNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = mobileBankingAccount;
                        auditLog.Action = "Mobile Banking Account:Delete record with id " + mobileBankingAccount.Id;
                        auditLog.Result = "Success";
                    }
                    else
                    {
                        response.Message = "Not found any Mobile Banking Account";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchMobileBankingAccount(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(id);
                    if (mobileBankingAccount != null && DataController.IsReturnable(mobileBankingAccount, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = mobileBankingAccount;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<MobileBankingAccount> mobileBankingAccounts = await DataController.GetDataList<MobileBankingAccount>(token);
                    if (mobileBankingAccounts.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = mobileBankingAccounts;
                    }
                    else
                    {
                        response.Message = "Not found any Mobile Banking Accounts";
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
        public async Task<ResponseMessage> SearchMobileBankingAccountForTable(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<MobileBankingAccount> mobileBankingAccounts, long count) = await TableDataProvider.GetTableData2
                    <MobileBankingAccount>(request.Content, token);
                List<MobileBankingAccountDetailsViewModel> mobileBankingAccountDetailsViewModels = new List<MobileBankingAccountDetailsViewModel>();
                if (mobileBankingAccounts.Count > 0)
                {
                    foreach (MobileBankingAccount mobileBankingAccount in mobileBankingAccounts)
                    {
                        MobileBankingAccountDetailsViewModel mobileBankingAccountDetailsViewModel = new MobileBankingAccountDetailsViewModel
                        {
                            Id = mobileBankingAccount.Id,
                            MobileBankingAccountNo = mobileBankingAccount.MobileBankingAccountNo,
                            MobileBankingMobileNo = mobileBankingAccount.MobileBankingMobileNo,
                            MobileBankingAccName = mobileBankingAccount.MobileBankingAccName,
                            MobileBankingAccTypeName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType),
                            MobileBankingTypeName = Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType),
                            InstituteId = mobileBankingAccount.InstituteId,
                            CampusId = mobileBankingAccount.CampusId,
                            Status = mobileBankingAccount.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(mobileBankingAccount.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(mobileBankingAccount, "MobileBankingAccId")
                        };
                        mobileBankingAccountDetailsViewModels.Add(mobileBankingAccountDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = mobileBankingAccountDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, MobileBankingAccount>(request.Content, "Status", token),
                    bankingTypeVal = TableDataProvider.GetAllStatusWithValue<MobileBankingType, MobileBankingAccount>(request.Content, "MobileBankingType", token),
                    accountTypeVal = TableDataProvider.GetAllStatusWithValue<MobileBankingAccType, MobileBankingAccount>(request.Content, "MobileBankingAccType", token)
                };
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
                    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(id);

                    if (mobileBankingAccount != null && DataController.IsReturnable(mobileBankingAccount, token))
                    {
                        MobileBankingAccountDetailsViewModel mobileBankingAccountDetailsViewModel = new MobileBankingAccountDetailsViewModel
                        {
                            Id = mobileBankingAccount.Id,
                            MobileBankingAccountNo = mobileBankingAccount.MobileBankingAccountNo,
                            MobileBankingMobileNo = mobileBankingAccount.MobileBankingMobileNo,
                            MobileBankingAccName = mobileBankingAccount.MobileBankingAccName,
                            MobileBankingAccTypeName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType),
                            MobileBankingTypeName = Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType),
                            InstituteId = mobileBankingAccount.InstituteId,
                            CampusId = mobileBankingAccount.CampusId,
                            ActionHistory = await HistoryDetector.GetHistory(mobileBankingAccount.ActionHistory, accessToken),
                            Status = mobileBankingAccount.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(mobileBankingAccount.Status)
                        };
                        response.ResponseObj = mobileBankingAccountDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Mobile Banking Account";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Mobile Banking Account:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }

    }
}
