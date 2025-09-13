using BalanceTransfer.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace BalanceTransfer.BLL
{
    public class BankAccountBLL
    {
        private readonly IRepository<BankAccount> bankAccountRepository;
        AuditLog auditLog = new AuditLog();
        public BankAccountBLL(IRepository<BankAccount> bankAccountRepository)
        {
            this.bankAccountRepository = bankAccountRepository;
        }
        public async Task<ResponseMessage> CreateBankAccount(BankAccountViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<BankAccount>
                    (await bankAccountRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                BankAccount bankAccount = new BankAccount();
                bankAccount.Id = codeAndId.Id + 1;
                bankAccount.InstituteId = token.InstituteID;
                bankAccount.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                bankAccount.BankAccountNo = codeAndId.No;
                bankAccount.BankName = model.BankName;
                bankAccount.AccountName = model.AccountName;
                bankAccount.BranchName = model.BranchName;
                bankAccount.AccountNo = model.AccountNo;
                bankAccount.AccountType = model.AccountType;
                bankAccount.TransectionType = model.TransectionType;
                bankAccount.Status = (byte)Status.Active;
                (bankAccount, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<BankAccount>("Create", bankAccount, token);
                BankAccount result = await bankAccountRepository.AddAsync(bankAccount);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Bank Account:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Bank Account Created Successfully With ID: " + result.BankAccountNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Bank Account! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateBankAccount(BankAccountViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                BankAccount bankAccount = await bankAccountRepository.GetAsync(model.Id);
                BankAccount oldBankAccount = HistoryDetector.CloneObject<BankAccount>(bankAccount);
                if (bankAccount != null)
                {
                    bankAccount.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    bankAccount.BankName = model.BankName;
                    bankAccount.AccountName = model.AccountName;
                    bankAccount.BranchName = model.BranchName;
                    bankAccount.AccountNo = model.AccountNo;
                    bankAccount.AccountType = model.AccountType;
                    bankAccount.TransectionType = model.TransectionType;
                    bankAccount.Status = (byte)model.Status;

                    bankAccount = HistoryDetector.ObjectChangeDetector<BankAccount>
                        (oldBankAccount, bankAccount, token, out bool isChanges, auditLog);
                    if (isChanges)
                    {
                        BankAccount result = await bankAccountRepository.UpdateAsync(bankAccount);

                        if (result != null)
                        {
                            if (result.Status == (byte)Status.Active && model.OnAction)
                            {
                                response.ResponseObj = result;
                                response.Message = "Bank Account Activated Successfully With ID: " + result.BankAccountNo;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else if (result.Status == (byte)Status.InActive && model.OnAction)
                            {
                                response.ResponseObj = result;
                                response.Message = "Bank Account Diactivated Successfully With ID: " + result.BankAccountNo;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                            else
                            {
                                response.ResponseObj = result;
                                response.Message = "Bank Account Updated Successfully With ID: " + result.BankAccountNo;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                        auditLog.Result = "Success";
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.BankAccountNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Bank Account! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> DeleteBankAccount(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    BankAccount bankAccount = await bankAccountRepository.GetAsync(id);
                    if (bankAccount != null && DataController.IsReturnable(bankAccount, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<BankAccount>(bankAccount))
                        {
                            await bankAccountRepository.DeleteAsync(bankAccount);
                            auditLog.Action = "Bank Account:Delete record with id " + bankAccount.Id;
                            auditLog.Result = "Success";
                            response.Message = "Bank Account Deleted Successfully with id: " + bankAccount.BankAccountNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = bankAccount;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            auditLog.Result = "Failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }

                    }
                    else
                    {
                        response.Message = "Not found any Bank Account";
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
        public async Task<ResponseMessage> SearchBankAccount(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    BankAccount bankAccount = await bankAccountRepository.GetAsync(id);
                    if (bankAccount != null && DataController.IsReturnable(bankAccount, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bankAccount;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<BankAccount> bankAccounts = await DataController.GetDataList<BankAccount>(token);
                    if (bankAccounts.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bankAccounts;
                    }
                    else
                    {
                        response.Message = "Not found any Bank Accounts";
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
        public async Task<ResponseMessage> searchBankAccountForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<BankAccount> bankAccounts, long count) = await TableDataProvider.GetTableData2<BankAccount>(request.Content, token);
                List<BankAccountDetailsViewModel> bankAccountDetailsViewModels = new List<BankAccountDetailsViewModel>();
                if (bankAccounts.Count > 0)
                {
                    foreach (BankAccount bankAccount in bankAccounts)
                    {
                        BankAccountDetailsViewModel bankAccountDetailsViewModel = new BankAccountDetailsViewModel
                        {
                            Id = bankAccount.Id,
                            BankAccountNo = bankAccount.BankAccountNo,
                            BankName = bankAccount.BankName,
                            BranchName = bankAccount.BranchName,
                            AccountName = bankAccount.AccountName,
                            AccountNo = bankAccount.AccountNo,
                            AccountTypeName = Formater.GetEnumValueDescription<BankAccountType>(bankAccount.AccountType),
                            TransectionTypeName = Formater.GetEnumValueDescription<AccountTransectionType>(bankAccount.TransectionType),
                            InstituteId = bankAccount.InstituteId,
                            CampusId = bankAccount.CampusId,
                            Status = bankAccount.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(bankAccount.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(bankAccount)
                        };
                        bankAccountDetailsViewModels.Add(bankAccountDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = bankAccountDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, BankAccount>(request.Content, "Status", token),
                    accountTypeVal = TableDataProvider.GetAllStatusWithValue<BankAccountType, BankAccount>(request.Content, "AccountType", token),
                    transectionVal = TableDataProvider.GetAllStatusWithValue<AccountTransectionType, BankAccount>(request.Content, "TransectionType", token)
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
                    BankAccount bankAccount = await bankAccountRepository.GetAsync(id);

                    if (bankAccount != null)
                    {
                        BankAccountDetailsViewModel bankAccountDetailsViewModel = new BankAccountDetailsViewModel
                        {
                            BankAccountNo = bankAccount.BankAccountNo,
                            BankName = bankAccount.BankName,
                            BranchName = bankAccount.BranchName,
                            AccountName = bankAccount.AccountName,
                            AccountNo = bankAccount.AccountNo,
                            AccountTypeName = Formater.GetEnumValueDescription<BankAccountType>(bankAccount.AccountType),
                            TransectionTypeName = Formater.GetEnumValueDescription<AccountTransectionType>(bankAccount.TransectionType),
                            ActionHistory = await HistoryDetector.GetHistory(bankAccount.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(bankAccount.Status)
                        };
                        response.ResponseObj = bankAccountDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Bank Account";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Bank Account:Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        //public async Task<bool> IsDeletableWithInstruement(UserAuthorization token)
        //{
        //    List<object> list = new List<object>();
        //    List<DonationCollection> data1 = await DataController.GetDataList<DonationCollection>(token);
        //    List<DiningBillCollection> data2 = await DataController.GetDataList<DiningBillCollection>(token);
        //    List<DonationDistribution> data3 = await DataController.GetDataList<DonationDistribution>(token);
        //    List<ExpenseVoucher> data4 = await DataController.GetDataList<ExpenseVoucher>(token);
        //    List<FeeCollection> data5 = await DataController.GetDataList<FeeCollection>(token);
        //    list.Add(data1);
        //    list.Add(data2);
        //    list.Add(data3);
        //    list.Add(data4);
        //    list.Add(data5);
        //    foreach (var item in list)
        //    {
        //        InstruementViewModel instruementData = JsonConvert.DeserializeObject<InstruementViewModel>(item['Instrument']);
        //        BankAccount bankAccount = await bankAccountRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID
        //        && x.CampusId == token.CampusID && x.Id == instruementData.BankAccountId);
        //        if (bankAccount == null)
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}
    }
}
