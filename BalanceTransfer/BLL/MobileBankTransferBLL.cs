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
    public class MobileBankTransferBLL
    {
        private readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
        private readonly IRepository<MobileBankingTransfer> mobileBankingTransferRepository;
        private readonly BalanceCheckerBLL balanceChecker;
        AuditLog auditLog = new AuditLog();
        public MobileBankTransferBLL(IRepository<MobileBankingAccount> mobileBankingAccountRepository,
            IRepository<MobileBankingTransfer> mobileBankingTransferRepository, BalanceCheckerBLL balanceChecker)
        {
            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
            this.mobileBankingTransferRepository = mobileBankingTransferRepository;
            this.balanceChecker = balanceChecker;
        }
        public async Task<ResponseMessage> CreateMobileBankingTransfer(MobileBankTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (!(model.Deposit > 0) && !(model.Withdraw > 0))
                {
                    throw new InvalidOperationException();
                }
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<MobileBankingTransfer>
                    (await mobileBankingTransferRepository.GetAsync(), model.CampusId > 0 ?
                    (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                MobileBankingTransfer mobileBankingTransfer = new MobileBankingTransfer()
                {
                    Id = codeAndId.Id + 1,
                    MobileBankingTransferNo = codeAndId.No,
                    MobileBankingAccId = model.MobileBankingAccId,
                    Deposit = model.Deposit,
                    Withdraw = model.Withdraw,
                    Note = model.Note,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    TransectionDate = AppHelper.GetDateWithTimeSpan(model.TransectionDate),
                    TransferFrom = model.TransferFrom > 0 ? model.TransferFrom : (byte)TransferFromForm.MobileBankingTranfer,
                    TransectionNo = model.TransectionNo,
                    Status = model.Status > 0 ? (byte)model.Status : (byte)TransferStatus.Saved
                };
                (mobileBankingTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<MobileBankingTransfer>("Create", mobileBankingTransfer, token);
                if (model.RequestBy > 0)
                {
                    mobileBankingTransfer.ObjActionHistory.RejectedBy = model.RequestBy;
                    mobileBankingTransfer.ObjActionHistory.RequestedDate = model.RequestDate;
                    (mobileBankingTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<MobileBankingTransfer>("Request", mobileBankingTransfer, token);
                }
                else
                {
                    mobileBankingTransfer.ObjActionHistory.RejectedBy = token.UserID;
                    mobileBankingTransfer.ObjActionHistory.RequestedDate = DateTime.UtcNow;
                    (mobileBankingTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<MobileBankingTransfer>("Request", mobileBankingTransfer, token);
                }
                //if (await decisionMakingBLL.IsLoggedinUserResponsilbleDecision(token))
                //{
                //    if (model.RequestBy != token.UserID)
                //    {
                //        throw new InvalidOperationException();
                //    }
                //    mobileBankingTransfer.RequestBy = token.UserID;
                //}
                //else
                //{
                //    mobileBankingTransfer.RequestBy = (long)model.RequestBy;
                //}
                (mobileBankingTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<MobileBankingTransfer>("Create", mobileBankingTransfer, token);
                MobileBankingTransfer result = await mobileBankingTransferRepository.AddAsync(mobileBankingTransfer);

                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Mobile Banking Transfer:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Mobile Bank Transfer Created Successfully With ID: " + result.MobileBankingTransferNo;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Mobile Bank Transfer! Please try again...";
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> UpdateMobileBankingTransfer(MobileBankTransferViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                if (model.Deposit == 0 && model.Withdraw == 0)
                {
                    throw new InvalidOperationException();
                }
                MobileBankingTransfer mobileBankTransfer = await mobileBankingTransferRepository.GetAsync(model.Id);
                MobileBankingTransfer oldMobileBankingTransfer = HistoryDetector.CloneObject<MobileBankingTransfer>(mobileBankTransfer);
                if (mobileBankTransfer != null)
                {
                    bool isChanges = false;
                    mobileBankTransfer.Status = model.Status > 0 ? (byte)model.Status : mobileBankTransfer.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (mobileBankTransfer, model.ActionName) = HistoryDetector.DetectChangesOnRowAction
                            <MobileBankingTransfer>(model.ActionName, mobileBankTransfer, token);
                    }
                    else
                    {
                        mobileBankTransfer.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        mobileBankTransfer.MobileBankingAccId = model.MobileBankingAccId;
                        mobileBankTransfer.Deposit = model.Deposit;
                        mobileBankTransfer.Withdraw = model.Withdraw;
                        mobileBankTransfer.Note = model.Note;
                        mobileBankTransfer.TransectionNo = model.TransectionNo;
                        mobileBankTransfer.TransectionDate = model.TransectionDate;
                        HistoryDetector.ObjectChangeDetector<MobileBankingTransfer>
                            (oldMobileBankingTransfer, mobileBankTransfer, token, out isChanges, auditLog);
                    }
                    decimal balance = 0;
                    if (model.Status == (byte)TransferStatus.Requested)
                        balance = await balanceChecker.CheckBalance((byte)PaymentMode.MobileBanking, mobileBankTransfer.Deposit > 0 ?
                            token.UserID : mobileBankTransfer.MobileBankingAccId, token, accessToken);
                    if (model.Status != (byte)TransferStatus.Requested || mobileBankTransfer.Deposit > 0 ||
                        balance - mobileBankTransfer.Withdraw > 0 || mobileBankTransfer.Status == (byte)TransferStatus.Saved)
                    {
                        if (isChanges)
                        {
                            MobileBankingTransfer result = await mobileBankingTransferRepository.UpdateAsync(mobileBankTransfer);

                            if (result.TransferFrom == (byte)TransferFromForm.FeeCollection &&
                                model.Status == (byte)TransferStatus.Approved)
                            {
                                string feeCollectionNo = result.Note.Contains('-') ?
                                    result.Note.Substring(result.Note.LastIndexOf("-") + 1, (result.Note.Length - result.Note.LastIndexOf("-")) - 1) : null;
                                if (feeCollectionNo != null)
                                {
                                    List<FeeCollection> feeCollections = await ApiHelper.ApiPostAsync<List<FeeCollection>>("0", "FeeCollection/search", accessToken);
                                    //FeeCollection feeCollection = feeCollectionRepository.GetAsync().Result
                                    //    .Where(x => x.FeeCollectionNo == feeCollectionNo).FirstOrDefault();
                                    FeeCollection feeCollection = feeCollections.Find(x => x.FeeCollectionNo == feeCollectionNo);
                                    if (feeCollection != null)
                                    {
                                        FeeCollectionViewModel feeCollModel = new FeeCollectionViewModel();
                                        feeCollModel.Id = feeCollection.Id;
                                        feeCollModel.Status = (byte)FeeCollectionStatus.Approved;
                                        feeCollModel.ActionName = "Approve";
                                        //feeCollection.Status = (byte)FeeCollectionStatus.Approved;

                                        FeeCollection resultFeeCollection = await ApiHelper.ApiPostAsync<FeeCollection>(feeCollModel.ToString(), "FeeCollection/Update", accessToken);

                                        //var resultFeeCollection = await feeCollectionRepository.UpdateAsync(feeCollection);
                                        if (resultFeeCollection != null)
                                        {
                                            response.Message = "Mobile Bank Transfer Approved Successfully";
                                            response.StatusCode = (byte)StatusCode.Success;
                                        }
                                        else
                                        {
                                            result.Status = (byte)TransferStatus.Requested;
                                            await mobileBankingTransferRepository.UpdateAsync(result);
                                            response.Message = "Mobile Bank Transfer Approved Failed";
                                            response.StatusCode = (byte)StatusCode.Failed;
                                        }
                                    }
                                }
                            }
                            if (result.TransferFrom == (byte)TransferFromForm.DonationCollection &&
                                model.Status == (byte)TransferStatus.Approved)
                            {
                                string donationCollectionId = result.Note.Contains('-') ?
                                    result.Note.Substring(result.Note.LastIndexOf("-") + 1,
                                    (result.Note.Length - result.Note.LastIndexOf("-")) - 1) : null;
                                if (donationCollectionId != null)
                                {
                                    DonationCollection donationCollection = await ApiHelper.ApiPostAsync<DonationCollection>(donationCollectionId, "DonationCollection/search", accessToken);

                                    //DonationCollection donationCollection = await
                                    //    donationCollectionRepository.GetAsync(Int64.Parse(donationCollectionId));
                                    if (donationCollection != null)
                                    {
                                        DonationCollectionViewModel dCollection = new DonationCollectionViewModel();
                                        dCollection.Id = donationCollection.Id;
                                        dCollection.Status = (byte)TransferStatus.Approved;
                                        dCollection.ActionName = "Approve";
                                        //donationCollection.Status = (byte)TransferStatus.Approved;
                                        //var donationCollectionResult = await donationCollectionRepository.UpdateAsync(donationCollection);
                                        DonationCollection donationCollectionResult = await ApiHelper.ApiPostAsync<DonationCollection>(dCollection.ToString(), "DonationCollection/Update", accessToken);
                                        if (donationCollectionResult != null)
                                        {
                                            response.Message = "Mobile Bank Transfer Approved Successfully";
                                            response.StatusCode = (byte)StatusCode.Success;
                                        }
                                        else
                                        {
                                            result.Status = (byte)TransferStatus.Requested;
                                            await mobileBankingTransferRepository.UpdateAsync(result);
                                            response.Message = "Mobile Bank Transfer Approved Failed";
                                            response.StatusCode = (byte)StatusCode.Failed;
                                        }
                                    }
                                }
                            }
                            response.ResponseObj = await GetTableData(result, accessToken);
                            response.Message = AppHelper.GetResponseMessage<MobileBankingTransfer>(model.ActionName);
                            response.StatusCode = (byte)StatusCode.Success;
                            auditLog.Result = "Success";
                        }
                    }
                    else
                    {
                        response.Message = "This mobile bank account don't have enough blance to submit this transfer";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Mobile Bank Transfer With ID: " + model.MobileBankingTransferNo;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Mobile Bank Transfer! Please try again...";
                response.StatusCode = (byte)StatusCode.Exception;
            }
            //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            return response;
        }
        public async Task<ResponseMessage> searchMobileBankTransferForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<MobileBankingTransfer> mobileBankTransfers, long count) = await TableDataProvider.GetTableData2<MobileBankingTransfer>(request.Content, token);
                List<MobileBankTransferDetailsViewModel> mobileBankTransferDetailsViewModels = new List<MobileBankTransferDetailsViewModel>();
                if (mobileBankTransfers.Count > 0)
                {
                    foreach (MobileBankingTransfer mobileBankTransfer in mobileBankTransfers)
                    {
                        if (mobileBankTransfer.Deposit > 0 || mobileBankTransfer.Withdraw > 0)
                            mobileBankTransferDetailsViewModels.Add(await GetTableData(mobileBankTransfer, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = mobileBankTransferDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<TransferStatus, MobileBankingTransfer>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<MobileBankTransferDetailsViewModel> GetTableData(MobileBankingTransfer mobileBankTransfer, string accessToken)
        {
            List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

            MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository
                            .GetAsync(mobileBankTransfer.MobileBankingAccId);
            MobileBankTransferDetailsViewModel mobileBankTransferDetailsViewModel = new MobileBankTransferDetailsViewModel
            {
                Id = mobileBankTransfer.Id,
                MobileBankingTransferNo = mobileBankTransfer.MobileBankingTransferNo,
                RequestDateString = Formater.FormatDateddMMyyyy(mobileBankTransfer.ObjActionHistory.RequestedDate),
                TransectionDateString = Formater.FormatDateddMMyyyy(mobileBankTransfer.TransectionDate),
                TransectionDate = mobileBankTransfer.TransectionDate,
                Note = mobileBankTransfer.Note,
                Status = mobileBankTransfer.Status,
                Deposit = mobileBankTransfer.Deposit > 0 ? mobileBankTransfer.Deposit : 0,
                Withdraw = mobileBankTransfer.Withdraw > 0 ? mobileBankTransfer.Withdraw : 0,
                RequestBy = mobileBankTransfer.ObjActionHistory.RequestedBy,
                RequestDate = mobileBankTransfer.ObjActionHistory.RequestedDate,
                CapturedBy = mobileBankTransfer.ObjActionHistory.CreatedBy,
                MobileBankingAccId = mobileBankTransfer.MobileBankingAccId,
                InstituteId = mobileBankTransfer.InstituteId,
                CampusId = mobileBankTransfer.CampusId,
                IsFormVoucher = mobileBankTransfer.TransferFrom == (byte)TransferFromForm.ExpenseVoucher,
                StatusName = Formater.GetEnumValueDescription<TransferStatus>(mobileBankTransfer.Status),
                Actions = new long?[] { mobileBankTransfer.ObjActionHistory.RejectedBy, mobileBankTransfer.ObjActionHistory.RequestedBy, mobileBankTransfer.ObjActionHistory.ApprovedBy },
                TransferFrom = mobileBankTransfer.TransferFrom
            };
            if (mobileBankTransfer.Deposit > 0)
            {
                mobileBankTransferDetailsViewModel.FromToUser = mobileBankTransfer.ObjActionHistory.RequestedBy > 0 ?
                    (users.Find(x => x.Id == Convert.ToInt64
                    (mobileBankTransfer.ObjActionHistory.RequestedBy)).FullName + " Deposite To "
                    + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) +
                    "-" + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) +
                    ", " + mobileBankingAccount.MobileBankingMobileNo) : "N/A";
                mobileBankTransferDetailsViewModel.IsSent = false;
                mobileBankTransferDetailsViewModel.IsReceived = true;
            }
            else if (mobileBankTransfer.Withdraw > 0)
            {
                mobileBankTransferDetailsViewModel.FromToUser = mobileBankTransfer.ObjActionHistory.RequestedBy > 0 ? (users.Find(x => x.Id == Convert.ToInt64
                    (mobileBankTransfer.ObjActionHistory.RequestedBy)).FullName
                    + " Withdrow From "
                    + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) +
                    "-" + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) +
                    ", " + mobileBankingAccount.MobileBankingMobileNo) : "N/A";
                mobileBankTransferDetailsViewModel.IsSent = true;
                mobileBankTransferDetailsViewModel.IsReceived = false;
            }
            //else
            //{
            //    continue;
            //}
            return mobileBankTransferDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchMobileBankTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    MobileBankingTransfer mobileBankingTransfer = await mobileBankingTransferRepository.GetAsync(id);
                    if (mobileBankingTransfer != null && DataController.IsReturnable(mobileBankingTransfer, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = mobileBankingTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<MobileBankingTransfer> mobileBankingTransfers = await DataController.GetDataList<MobileBankingTransfer>(token);
                    if (mobileBankingTransfers != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = mobileBankingTransfers;
                    }
                    else
                    {
                        response.Message = "Not found any Mobile Bank Transfers";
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
        public async Task<ResponseMessage> DeleteMobileBankTransfer(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    MobileBankingTransfer mobileBankingTransfer = await mobileBankingTransferRepository.GetAsync(id);
                    if (mobileBankingTransfer != null)
                    {
                        await mobileBankingTransferRepository.DeleteAsync(mobileBankingTransfer);
                        auditLog.Action = "Mobile Banking Transfer:Delete record with id " + mobileBankingTransfer.Id;
                        auditLog.Result = "Success";
                        response.Message = "Mobile Bank Transfer Deleted Succesfully with id: "
                            + mobileBankingTransfer.MobileBankingTransferNo;
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = mobileBankingTransfer;
                    }
                    else
                    {
                        response.Message = "Not found any Mobile Bank Transfer";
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
                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                    MobileBankingTransfer mobileBankingTransfer = await mobileBankingTransferRepository.GetAsync(id);
                    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository
                            .GetAsync(mobileBankingTransfer.MobileBankingAccId);

                    if (mobileBankingTransfer != null && DataController.IsReturnable(mobileBankingTransfer, token))
                    {
                        MobileBankTransferDetailsViewModel mobileBankTransferDetailsViewModel = new MobileBankTransferDetailsViewModel
                        {
                            MobileBankingTransferNo = mobileBankingTransfer.MobileBankingTransferNo,
                            MobileBankingAccId = mobileBankingTransfer.MobileBankingAccId,
                            Deposit = mobileBankingTransfer.Deposit,
                            Note = mobileBankingTransfer.Note,
                            Withdraw = mobileBankingTransfer.Withdraw,
                            TransectionNo = mobileBankingTransfer.TransectionNo,
                            TransectionDateString = Formater.FormatDateddMMyyyy(mobileBankingTransfer.TransectionDate),
                            ActionHistory = await HistoryDetector.GetHistory(mobileBankingTransfer.ActionHistory, accessToken),
                            Status = mobileBankingTransfer.Status,
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(mobileBankingTransfer.Status)
                        };
                        if (mobileBankingTransfer.Deposit > 0)
                        {
                            mobileBankTransferDetailsViewModel.FromToUser = mobileBankingTransfer.ObjActionHistory.RejectedBy != null ? users.Find(x => x.Id == Convert.ToInt64
                                (mobileBankingTransfer.ObjActionHistory.RequestedBy)).FullName : null + " Deposite To "
                                + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) +
                                "-" + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) +
                                ", " + mobileBankingAccount.MobileBankingMobileNo;
                            mobileBankTransferDetailsViewModel.IsSent = false;
                            mobileBankTransferDetailsViewModel.IsReceived = true;
                        }
                        else if (mobileBankingTransfer.Withdraw > 0)
                        {
                            mobileBankTransferDetailsViewModel.FromToUser = mobileBankingTransfer.ObjActionHistory.RejectedBy != null ? users.Find(x => x.Id == Convert.ToInt64
                                (mobileBankingTransfer.ObjActionHistory.RequestedBy)).FullName : null
                                + " Withdrow From "
                                + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) +
                                "-" + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) +
                                ", " + mobileBankingAccount.MobileBankingMobileNo;
                            mobileBankTransferDetailsViewModel.IsSent = true;
                            mobileBankTransferDetailsViewModel.IsReceived = false;
                        }
                        response.ResponseObj = mobileBankTransferDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Mobile Bank Transfer";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Mobile Banking Transfer:Search Details for id " + id;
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
                CreateMoblieBankTransferViewModel createMoblieBankTransferViewModel = new CreateMoblieBankTransferViewModel();
                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                users = users.FindAll(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
                List<MobileBankingAccount> mobileBankAccounts = await DataController.GetDataList<MobileBankingAccount>(token);
                List<MobileBankTransferDetailsViewModel> mobileBankTransferDetailsViewModels = new List<MobileBankTransferDetailsViewModel>();
                foreach (MobileBankingAccount mAccount in mobileBankAccounts)
                {
                    MobileBankTransferDetailsViewModel bankTransferDetailsViewModel = new MobileBankTransferDetailsViewModel
                    {
                        Id = mAccount.Id,
                        FromToUser = mAccount.MobileBankingAccName + ", " + Formater.GetEnumValueDescription<MobileBankingAccType>(mAccount.MobileBankingAccType) +
                                "-" + Formater.GetEnumValueDescription<MobileBankingType>(mAccount.MobileBankingType) +
                                "-" + mAccount.MobileBankingMobileNo
                    };
                    mobileBankTransferDetailsViewModels.Add(bankTransferDetailsViewModel);
                }
                createMoblieBankTransferViewModel.MobileBankAccounts = mobileBankTransferDetailsViewModels;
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
                //if (createMoblieBankTransferViewModel.Decision = await decisionMakingBLL.IsLoggedinUserResponsilbleDecision(token))
                //{
                //    createMoblieBankTransferViewModel.Users = userViewModels.Where(x => x.UserId == token.UserID).ToList();
                //}
                //else
                //{
                createMoblieBankTransferViewModel.Users = userViewModels;
                //}
                response.ResponseObj = createMoblieBankTransferViewModel;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
