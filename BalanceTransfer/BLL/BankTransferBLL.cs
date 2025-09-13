using BalanceTransfer.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace BalanceTransfer.BLL
{
    public class BankTransferBLL
    {
        private readonly IRepository<BankTransfer> bankTransferRepository;
        private readonly IRepository<BankAccount> bankAccountRepository;
        private readonly BalanceCheckerBLL balanceChecker;
        AuditLog auditLog = new AuditLog();
        public BankTransferBLL(IRepository<BankTransfer> bankTransferRepository,
            IRepository<BankAccount> bankAccountRepository, BalanceCheckerBLL balanceChecker)
        {
            this.bankTransferRepository = bankTransferRepository;
            this.bankAccountRepository = bankAccountRepository;
            this.balanceChecker = balanceChecker;
        }
        public async Task<ResponseMessage> CreateBankTransfer(BankTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<BankTransfer>
                    (await bankTransferRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                if (model.Deposit == 0 && model.Withdraw == 0)
                {
                    throw new InvalidOperationException();
                }
                BankTransfer bankTransfer = new BankTransfer();
                bankTransfer.Id = codeAndId.Id + 1;
                bankTransfer.PaymentDocument = model.IsFormVoucher ? model.PaymentDocumentName :
                    model.PaymentDocument != null ? FileUploader.UploadFileToCDrive(model.PaymentDocument, "PaymentDocument",
                    model.PaymentDocumentName) : null;
                bankTransfer.BankTransferNo = codeAndId.No;
                bankTransfer.BankAccountId = model.BankAccountId;
                bankTransfer.TransectionNo = model.TransectionNo;
                bankTransfer.TransectionDate = AppHelper.GetDateWithTimeSpan(model.TransectionDate);
                bankTransfer.Deposit = model.Deposit;
                bankTransfer.Withdraw = model.Withdraw;
                bankTransfer.Note = model.Note;
                bankTransfer.InstituteId = token.InstituteID;
                bankTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                bankTransfer.TransferFromForm = model.TransferFromForm > 0 ?
                model.TransferFromForm : (byte)TransferFromForm.BankTransfer;
                bankTransfer.Status = model.Status > 0 ? (byte)model.Status : (byte)TransferStatus.Saved;
                
                if (model.RequestBy > 0)
                {
                    bankTransfer.RequestBy = model.RequestBy;
                    bankTransfer.RequestDate = model.RequestDate;
                }
                //if (await decisionMakingBLL.IsLoggedinUserResponsilbleDecision(token))
                //{
                //    if (model.RequestBy != token.UserID)
                //    {
                //        throw new InvalidOperationException();
                //    }
                //    bankTransfer.RequestBy = token.UserID;
                //}
                else
                {
                    bankTransfer.RequestBy = token.UserID;
                    bankTransfer.RequestDate = DateTime.UtcNow;
                }
                (bankTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<BankTransfer>("Create", bankTransfer, token);
                BankTransfer result = await bankTransferRepository.AddAsync(bankTransfer);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Bank Transfer : Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Bank Transfer Created Successfully With ID: " + result.BankTransferNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Bank Transfer! Please try again...";
            }
            ////response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateBankTransfer(BankTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (model.Deposit == 0 && model.Withdraw == 0)
                {
                    throw new InvalidOperationException();
                }
                BankTransfer bankTransfer = await bankTransferRepository.GetAsync(model.Id);
                BankTransfer oldBankTransfer = HistoryDetector.CloneObject<BankTransfer>(bankTransfer);
                if (bankTransfer != null)
                {
                    bankTransfer.Status = model.Status > 0 ? (byte)model.Status : bankTransfer.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (bankTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<BankTransfer>(model.ActionName, bankTransfer, token);
                    }
                    else
                    {
                        bankTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        bankTransfer.BankAccountId = model.BankAccountId;
                        bankTransfer.Deposit = model.Deposit;
                        bankTransfer.Withdraw = model.Withdraw;
                        bankTransfer.Note = model.Note;
                        bankTransfer.TransectionNo = model.TransectionNo;
                        bankTransfer.TransectionDate = model.TransectionDate;
                        HistoryDetector.ObjectChangeDetector<BankTransfer>(oldBankTransfer, bankTransfer, token, out bool isChanges, auditLog);
                    }
                    decimal balance = 0;
                    if (model.Status == (byte)TransferStatus.Requested)
                        balance = await balanceChecker.CheckBalance((byte)PaymentMode.DepositeToBank,
                            bankTransfer.Deposit > 0 ? bankTransfer.ObjActionHistory.CreatedBy : bankTransfer.BankAccountId, token, accessToken);
                    if (model.Status != (byte)TransferStatus.Requested || (bankTransfer.Deposit > 0 && balance - bankTransfer.Deposit > 0)
                        || (bankTransfer.Withdraw > 0 && balance - bankTransfer.Withdraw > 0) || bankTransfer.Status == (byte)TransferStatus.Saved)
                    {
                        BankTransfer result = await bankTransferRepository.UpdateAsync(bankTransfer);
                        if (result.TransferFromForm == (byte)TransferFromForm.FeeCollection &&
                        model.Status == (byte)TransferStatus.Approved)
                        {
                            string feeCollectionNo = result.Note.Contains('-') ?
                                result.Note.Substring(result.Note.LastIndexOf("-") + 1, (result.Note.Length - result.Note.LastIndexOf("-")) - 1) : null;
                            if (feeCollectionNo != null)
                            {
                                List<FeeCollection> feeCollections = await ApiHelper.ApiPostAsync<List<FeeCollection>>("0", "FeeCollection/search", accessToken);

                                FeeCollection feeCollection = feeCollections.Find(x => x.FeeCollectionNo == feeCollectionNo);
                                //FeeCollection feeCollection = feeCollectionRepository.GetAsync().Result
                                //    .Where(x => x.FeeCollectionNo == feeCollectionNo).FirstOrDefault();
                                if (feeCollection != null)
                                {
                                    FeeCollectionViewModel collection = new FeeCollectionViewModel();
                                    collection.Id = feeCollection.Id;
                                    collection.Status = (byte)FeeCollectionStatus.Approved;
                                    collection.ActionName = "Approve";
                                    //feeCollection.Status = (byte)FeeCollectionStatus.Approved;
                                    FeeCollection resultFeeCollection = await ApiHelper.ApiPostAsync<FeeCollection>(JsonConvert.SerializeObject(collection), "FeeCollection/update", accessToken);
                                    //var resultFeeCollection = await feeCollectionRepository.UpdateAsync(feeCollection);
                                    if (resultFeeCollection != null)
                                    {
                                        response.Message = "Bank Transfer Approved Successfully";
                                        response.StatusCode = (byte)StatusCode.Success;
                                    }
                                    else
                                    {
                                        result.Status = (byte)TransferStatus.Requested;
                                        await bankTransferRepository.UpdateAsync(result);
                                        response.Message = "Bank Transfer Approved Failed";
                                        response.StatusCode = (byte)StatusCode.Failed;
                                    }
                                }
                            }
                        }
                        if (result.TransferFromForm == (byte)TransferFromForm.DonationCollection &&
                            model.Status == (byte)TransferStatus.Approved)
                        {
                            string donationCollectionId = result.Note.Contains('-') ?
                                result.Note.Substring(result.Note.LastIndexOf("-") + 1,
                                (result.Note.Length - result.Note.LastIndexOf("-")) - 1) : null;
                            if (donationCollectionId != null)
                            {
                                DonationCollection donationCollection = await ApiHelper.ApiPostAsync<DonationCollection>(donationCollectionId.ToString(), "DonationCollection/update", accessToken);

                                //DonationCollection donationCollection = await
                                //    donationCollectionRepository.GetAsync(Int64.Parse(donationCollectionId));
                                if (donationCollection != null)
                                {
                                    DonationCollectionViewModel dCollection = new DonationCollectionViewModel();
                                    dCollection.Id = donationCollection.Id;
                                    dCollection.Status = (byte)TransferStatus.Approved;
                                    dCollection.ActionName = "Approve";
                                    //donationCollection.Status = (byte)TransferStatus.Approved;

                                    DonationCollection donationCollectionResult = await ApiHelper.ApiPostAsync<DonationCollection>(JsonConvert.SerializeObject(dCollection), "DonationCollection/update", accessToken);

                                    //var donationCollectionResult = await donationCollectionRepository.UpdateAsync(donationCollection);
                                    if (donationCollectionResult != null)
                                    {
                                        response.Message = "Bank Transfer Approved Successfully";
                                        response.StatusCode = (byte)StatusCode.Success;
                                    }
                                    else
                                    {
                                        result.Status = (byte)TransferStatus.Requested;
                                        await bankTransferRepository.UpdateAsync(result);
                                        response.Message = "Bank Transfer Approved Failed";
                                        response.StatusCode = (byte)StatusCode.Failed;
                                    }
                                }
                            }
                        }
                        if (result != null && !model.OnAction)
                        {
                            response.ResponseObj = await GetTableData(result, accessToken);
                            response.Message = AppHelper.GetResponseMessage<BankTransfer>(model.ActionName) + " With ID: " + result.BankTransferNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            auditLog.Result = "Success";
                        }
                    }
                    else
                    {
                        response.Message = "This bank account don't have enough blance to submit this transfer";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Bank Transfer With ID: " + model.BTransferNo;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Bank Transfer! Please try again...";
                response.StatusCode = (byte)StatusCode.Exception;
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchBankTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    BankTransfer bankTransfer = await bankTransferRepository.GetAsync(id);
                    if (bankTransfer != null && DataController.IsReturnable(bankTransfer, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bankTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<BankTransfer> bankTransfers = await DataController.GetDataList<BankTransfer>(token);
                    if (bankTransfers.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bankTransfers;
                    }
                    else
                    {
                        response.Message = "Not found any Bank Transfers";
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
        public async Task<ResponseMessage> searchBankTransferForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<BankTransfer> bankTransfers, long count) = await TableDataProvider.GetTableData2<BankTransfer>(request.Content, token);
                List<BankTransferDetailsViewModel> bankTransferDetailsViewModels = new List<BankTransferDetailsViewModel>();
                if (bankTransfers.Count > 0)
                {
                    foreach (BankTransfer bankTransfer in bankTransfers)
                    {
                        bankTransferDetailsViewModels.Add(await GetTableData(bankTransfer, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = bankTransferDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<TransferStatus, BankTransfer>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<BankTransferDetailsViewModel> GetTableData(BankTransfer bankTransfer, string accessToken)
        {
            BankAccount bankAccount = await bankAccountRepository.GetAsync(bankTransfer.BankAccountId);
            BankTransferDetailsViewModel bankTransferDetailsViewModel = new BankTransferDetailsViewModel
            {
                Id = bankTransfer.Id,
                BTransferNo = bankTransfer.BankTransferNo,
                RequestDate = bankTransfer.RequestDate,
                Note = bankTransfer.Note,
                Status = bankTransfer.Status,
                Deposit = bankTransfer.Deposit,
                Withdraw = bankTransfer.Withdraw,
                RequestBy = bankTransfer.RequestBy,
                BankAccountId = bankTransfer.BankAccountId,
                InstituteId = bankTransfer.InstituteId,
                CampusId = bankTransfer.CampusId,
                StatusName = Formater.GetEnumValueDescription<TransferStatus>(bankTransfer.Status),
                TransectionDateString = Formater.FormatDateddMMyyyy(bankTransfer.TransectionDate),
                TransectionDate = bankTransfer.TransectionDate,
                TransferFromForm = bankTransfer.TransferFromForm,
                IsFormVoucher = bankTransfer.TransferFromForm == (byte)TransferFromForm.ExpenseVoucher,
                CreatedBy = bankTransfer.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(bankTransfer.ActionHistory)
            };
            List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

            if (bankTransfer.Deposit > 0 && bankTransfer.RequestBy > 0)
            {
                bankTransferDetailsViewModel.FromToUser = users.Find(x => x.Id == Convert.ToInt64(bankTransfer.RequestBy)).FullName + " Deposite To "
                    + bankAccount.AccountName + "-" + bankAccount.AccountNo + ", " + bankAccount.BankName + ", " + bankAccount.BranchName;
                bankTransferDetailsViewModel.IsSent = false;
                bankTransferDetailsViewModel.IsReceived = true;
            }
            else if (bankTransfer.Withdraw > 0 && bankTransfer.RequestBy > 0)
            {
                bankTransferDetailsViewModel.FromToUser = users.Find(x => x.Id == Convert.ToInt64(bankTransfer.RequestBy)).FullName + " Withdrow From "
                     + bankAccount.AccountName + "-" + bankAccount.AccountNo + ", " + bankAccount.BankName + ", " + bankAccount.BranchName;
                bankTransferDetailsViewModel.IsSent = true;
                bankTransferDetailsViewModel.IsReceived = false;
            }
            //else
            //{
            //    bankTransferTableViewModels.Add(bankTransferTableViewModel);
            //    continue;
            //}
            return bankTransferDetailsViewModel;
        }
        public async Task<ResponseMessage> DeleteBankTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    BankTransfer bankTransfer = await bankTransferRepository.GetAsync(id);
                    if (bankTransfer != null && DataController.IsReturnable(bankTransfer, token))
                    {
                        await bankTransferRepository.DeleteAsync(bankTransfer);
                        auditLog.Action = "Bank Transfer:Delete record with id " + bankTransfer.Id;
                        auditLog.Result = "Success";
                        response.Message = "Bank Transfer Deleted Succesfully with id: " + bankTransfer.BankTransferNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bankTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any Bank Transfer";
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
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    BankTransfer bankTransfer = await bankTransferRepository.GetAsync(id);

                    if (bankTransfer != null)
                    {
                        BankAccount bankAccount = await bankAccountRepository.GetAsync(bankTransfer.BankAccountId);
                        BankTransferDetailsViewModel bankTransferDetailsViewModel = new BankTransferDetailsViewModel
                        {
                            BTransferNo = bankTransfer.BankTransferNo,
                            BankAccountNo = bankAccount.AccountNo,
                            Deposit = bankTransfer.Deposit,
                            Note = bankTransfer.Note,
                            TransectionDateString = Formater.FormatDateddMMyyyy(bankTransfer.TransectionDate),
                            Withdraw = bankTransfer.Withdraw,
                            ActionHistory = await HistoryDetector.GetHistory(bankTransfer.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(bankTransfer.Status)
                        };
                        List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                        if (bankTransfer.Deposit > 0 && bankTransfer.RequestBy > 0)
                        {
                            bankTransferDetailsViewModel.FromToUser = users.Find(x => x.Id == bankTransfer.RequestBy).FullName + " Deposite To "
                                + bankAccount.AccountName + "-" + bankAccount.AccountNo + ", " + bankAccount.BankName + ", " + bankAccount.BranchName;
                            bankTransferDetailsViewModel.IsSent = false;
                            bankTransferDetailsViewModel.IsReceived = true;
                        }
                        else if (bankTransfer.Withdraw > 0 && bankTransfer.RequestBy > 0)
                        {
                            bankTransferDetailsViewModel.FromToUser = users.Find(x => x.Id == bankTransfer.RequestBy).FullName + " Withdrow From "
                                 + bankAccount.AccountName + "-" + bankAccount.AccountNo + ", " + bankAccount.BankName + ", " + bankAccount.BranchName;
                            bankTransferDetailsViewModel.IsSent = true;
                            bankTransferDetailsViewModel.IsReceived = false;
                        }
                        response.ResponseObj = bankTransferDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Bank Transfer";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Bank Transfer : Search Details for id " + id;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
           ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CreateBankTransferViewModel createBankTransferViewModel = new CreateBankTransferViewModel();
                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                users = users.FindAll(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
                createBankTransferViewModel.BankAccounts = await DataController.GetDataList<BankAccount>(token);
                List<UserViewModel> userViewModels = new List<UserViewModel>();
                foreach (var user in users)
                {
                    UserViewModel userViewModel = new UserViewModel
                    {
                        UserId = user.Id,
                        FullName = user.FullName
                    };
                    userViewModels.Add(userViewModel);
                }
                //if (createBankTransferViewModel.Decision = await decisionMakingBLL.IsLoggedinUserResponsilbleDecision(token))
                //{
                //    createBankTransferViewModel.Users = userViewModels.Where(x => x.UserId == token.UserID).ToList();
                //}
                //else
                //{
                createBankTransferViewModel.Users = userViewModels;
                //}
                response.ResponseObj = createBankTransferViewModel;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
