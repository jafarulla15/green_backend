using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Education.Common;
using Newtonsoft.Json;
using System.Reflection;
using System.Transactions;

namespace Education.BLL
{
    public class SwDonationCollectionBLL
    {
        private readonly IRepository<DonationCollection> donationCollectionRepository;
        private readonly IRepository<Donor> donorRepository;
        private readonly IRepository<DonationPayable> donationPayableRepository;
        private readonly SwDonorBLL donorBLL;
        private readonly IRepository<DonationSetting> donationSettingRepository;
        private readonly IRepository<DonationHead> donationHeadRepository;
        private readonly IRepository<DonationCollectionDetails> donationCollectionDetailsRepository;
        public SwDonationCollectionBLL(IRepository<DonationCollection> donationCollectionRepository, IRepository<Donor> donorRepository,
            IRepository<DonationPayable> donationPayableRepository, SwDonorBLL donorBLL, IRepository<DonationSetting> donationSettingRepository,
            IRepository<DonationHead> donationHeadRepository, IRepository<DonationCollectionDetails> donationCollectionDetailsRepository)
        {
            this.donationCollectionRepository = donationCollectionRepository;
            this.donorRepository = donorRepository;
            this.donationPayableRepository = donationPayableRepository;
            this.donorBLL = donorBLL;
            this.donationSettingRepository = donationSettingRepository;
            this.donationHeadRepository = donationHeadRepository;
            this.donationCollectionDetailsRepository = donationCollectionDetailsRepository;
        }
        public async Task<ResponseMessage> SaveDonationCollection(DonationCollectionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync(await donationCollectionRepository.GetAsync(),
                    model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ?
                    (long)model.InstituteId : token.InstituteID, accessToken);
                long collectionDetailsId = await IdGenerator.GenerateChildClassIdAsync(await donationCollectionDetailsRepository.GetAsync());
                if (model.Amount > 0)
                {
                    List<DonationCollectionDetails> donationCollectionDetails = new List<DonationCollectionDetails>();
                    InstruementViewModel instruementViewModel = model.Instrument == null ? null :
                        JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);
                    DonationCollection donationCollection = new DonationCollection()
                    {
                        Id = codeAndId.Id + 1,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        InstituteId = token.InstituteID,
                        DonationCollectionNo = codeAndId.No,
                        DonationCollectionNoUser = model.DonationCollectionNoUser,
                        Amount = model.Amount,
                        CollectionDate = AppHelper.GetDateWithTimeSpan(model.CollectionDate),
                        CollectionModeId = model.CollectionModeId,
                        DonationTypeId = (byte)DonationType.StudentWelfare,
                        DonorId = model.DonorId,
                        Instrument = model.Instrument,
                        Note = instruementViewModel == null ? model.Note : instruementViewModel.Note,
                        ResponsibleId = token.UserID
                    };
                    if (model.CollectionModeId == (byte)PaymentMode.Cash)
                    {
                        donationCollection.Status = (byte)TransferStatus.Approved;
                    }
                    else
                    {
                        donationCollection.Status = (byte)TransferStatus.Requested;
                        (donationCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationCollection>("Request", donationCollection, token);
                    }
                    (donationCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationCollection>("Create", donationCollection, token);
                    DonationCollection result = await donationCollectionRepository.AddAsync(donationCollection);
                    if (result != null)
                    {
                        foreach (DonationCollectionDetailsViewModel item in model.DonationCollectionDetails)
                        {
                            if (item.Amount > 0)
                            {
                                DonationCollectionDetails collectionDetails = new DonationCollectionDetails()
                                {
                                    Id = collectionDetailsId + 1,
                                    Amount = item.Amount,
                                    ApplicableTypeId = item.ApplicableTypeId,
                                    DonationCollectionId = result.Id,
                                    DonationSettingId = item.DonationSettingId,
                                    Status = model.CollectionModeId == (byte)PaymentMode.Cash ? (byte)TransferStatus.Approved : (byte)TransferStatus.Requested
                                };
                                donationCollectionDetails.Add(collectionDetails);
                                collectionDetailsId++;
                            }
                        }
                        var collectionDetailsResult = await donationCollectionDetailsRepository.AddRangeAsync(donationCollectionDetails);
                        if (collectionDetailsResult.Count > 0)
                        {
                            if (model.CollectionModeId == (byte)PaymentMode.AccountPayeeCheque)
                            {
                                BankTransferViewModel bankTransfer = new BankTransferViewModel();

                                bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                                bankTransfer.Deposit = model.Amount;
                                bankTransfer.RequestBy = token.UserID;
                                bankTransfer.TransferFromForm = (byte)TransferFromForm.DonationCollection;
                                bankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                                bankTransfer.Status = (byte)TransferStatus.Requested;
                                bankTransfer.Note = "This transaction if form donation collection with id-" + result.Id;

                                BankTransfer result1 = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);

                                if (result1 != null)
                                {
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.Message = "Donation Collection successfully.";
                                }
                                else
                                {
                                    await donationCollectionRepository.DeleteAsync(result);
                                    await donationCollectionDetailsRepository.DeleteRangeAsync(collectionDetailsResult);
                                    response.StatusCode = (byte)StatusCode.Failed;
                                    response.Message = "Failed to donate.";
                                }
                            }
                            else if (model.CollectionModeId == (byte)PaymentMode.DepositeToBank)
                            {
                                BankTransferViewModel bankTransfer = new BankTransferViewModel();

                                bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                                bankTransfer.Deposit = model.Amount;
                                bankTransfer.RequestBy = token.UserID;
                                bankTransfer.TransectionDate = (DateTime)instruementViewModel.DepositDate;
                                bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                                bankTransfer.TransferFromForm = (byte)TransferFromForm.DonationCollection;
                                bankTransfer.Status = (byte)TransferStatus.Requested;
                                bankTransfer.Note = "This transaction if form donation collection with id-" + result.Id;

                                BankTransfer result2 = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);
                                if (result2 != null)
                                {
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.Message = "Donation Collection successfully.";
                                }
                                else
                                {
                                    await donationCollectionRepository.DeleteAsync(result);
                                    await donationCollectionDetailsRepository.DeleteRangeAsync(collectionDetailsResult);
                                    response.StatusCode = (byte)StatusCode.Failed;
                                    response.Message = "Failed to donate.";
                                }
                            }
                            else if (model.CollectionModeId == (byte)PaymentMode.MobileBanking)
                            {
                                MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                                mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                                mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                                mobileBankTransfer.Deposit = model.Amount;
                                mobileBankTransfer.RequestBy = token.UserID;
                                mobileBankTransfer.TransectionDate = (DateTime)instruementViewModel.TransferDate;
                                mobileBankTransfer.TransferFrom = (byte)TransferFromForm.DonationCollection;
                                mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                                mobileBankTransfer.Note = "This transaction if form donation collection with id-" + result.Id;

                                MobileBankingTransfer result3 = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(mobileBankTransfer.ToString(), "MobileBankTransfer/save", accessToken);
                                if (result3 != null)
                                {
                                    response.StatusCode = (byte)StatusCode.Success;
                                    response.Message = "Donation Collection successfully.";
                                }
                                else
                                {
                                    await donationCollectionRepository.DeleteAsync(result);
                                    await donationCollectionDetailsRepository.DeleteRangeAsync(collectionDetailsResult);
                                    response.StatusCode = (byte)StatusCode.Failed;
                                    response.Message = "Failed to donate.";
                                }
                            }
                            else
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Donation Collection successfully.";
                            }

                        }
                        else
                        {
                            await donationCollectionRepository.DeleteAsync(result);
                            response.StatusCode = (byte)StatusCode.Failed;
                            response.Message = "Donation Collection save failed.";
                        }
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = "Donation Collection save failed.";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Donation Collection save failed.";
                }
            }
            catch (Exception e)
            {
                response.Message = "Unable to fetch data.";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationCollectionForTable(ResponseMessage response,
            RequestMessage request, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<DonationCollection> donationCollections, long count) = await TableDataProvider.GetTableData2<DonationCollection>(request.Content, token);
                List<DonationCollectionTableViewModel> donationCollectionTableViewModels = new List<DonationCollectionTableViewModel>();
                if (donationCollections.Count > 0)
                {
                    foreach (DonationCollection donationCollection in donationCollections)
                    {
                        donationCollectionTableViewModels.Add(await GetTableData(donationCollection, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = donationCollectionTableViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValueForSpecificEnum<TransferStatus, DonationCollection>(request.Content, "Status", token, (byte)DonationType.StudentWelfare, "DonationTypeId")
                };
            }
            catch (Exception e)
            {
                response.Message = "Unable to update donation collection.";
            }
            return response;
        }
        public async Task<DonationCollectionTableViewModel> GetTableData(DonationCollection donationCollection, string accessToken)
        {
            UserViewModel user = null;
            if (donationCollection.ObjActionHistory.RequestedBy > 0)
            {
                user = await ApiHelper.ApiPostAsync<UserViewModel>(donationCollection.ObjActionHistory.RequestedBy.ToString(), "User/search", accessToken);
            }
            DonationCollectionTableViewModel donationCollectionTableViewModel = new DonationCollectionTableViewModel
            {
                Id = donationCollection.Id,
                DonationCollectionId = donationCollection.Id,
                Amount = donationCollection.Amount,
                Note = donationCollection.Note,
                DonationCollectionNo = donationCollection.DonationCollectionNo,
                DonorName = donorRepository.Get(donationCollection.DonorId).Name,
                CollectionDateString = Formater.FormatDateddMMyyyy(donationCollection.CollectionDate),
                CollectionModeId = donationCollection.CollectionModeId,
                CollectionDate = donationCollection.CollectionDate,
                InstituteId = donationCollection.InstituteId,
                CampusId = donationCollection.CampusId,
                Status = donationCollection.Status,
                StatusName = Formater.GetEnumValueDescription<TransferStatus>(donationCollection.Status),
                CapturedBy = donationCollection.ObjActionHistory.CreatedBy,
                RequestByString = donationCollection.ObjActionHistory.RequestedBy > 0 ? user.FullName : "N/A",
                RequestedBy = donationCollection.ObjActionHistory.RequestedBy,
                Actions = HistoryDetector.GetActionPerformer(donationCollection.ActionHistory)
            };
            return donationCollectionTableViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    DonationCollection donationCollection = await donationCollectionRepository.GetAsync(id);

                    if (donationCollection != null)
                    {
                        UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(donationCollection.ResponsibleId.ToString(), "User/search", accessToken);

                        DonationCollectionTableViewModel donationCollectionTableViewModel = new DonationCollectionTableViewModel
                        {
                            CollectionModeName = Formater.GetEnumValueDescription<PaymentMode>(donationCollection.CollectionModeId),
                            DonationTypeName = Formater.GetEnumValueDescription<DonationType>(donationCollection.DonationTypeId),
                            ResponsibleName = user.FullName,
                            Amount = donationCollection.Amount,
                            Note = donationCollection.Note,
                            DonationCollectionNo = donationCollection.DonationCollectionNo,
                            DonorName = donorRepository.Get(donationCollection.DonorId).Name,
                            CollectionDateString = Formater.FormatDateddMMyyyy(donationCollection.CollectionDate),
                            InstituteId = donationCollection.InstituteId,
                            CampusId = donationCollection.CampusId,
                            Status = donationCollection.Status,
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(donationCollection.Status),
                            ActionHistory = await HistoryDetector.GetHistory(donationCollection.ActionHistory, accessToken)
                        };
                        if (donationCollection.Instrument != null)
                        {
                            InstruementViewModel instrument = JsonConvert.DeserializeObject<InstruementViewModel>(donationCollection.Instrument);

                            BankAccount bankAccount = await ApiHelper.ApiPostAsync<BankAccount>(instrument.BankAccountId.ToString(), "BankAccount/search", accessToken);

                            MobileBankingAccount mobileBankingAccount = await ApiHelper.ApiPostAsync<MobileBankingAccount>(instrument.MobileBankingAccId.ToString(), "MobileBankingAccount/search", accessToken);

                            ExternalPerson externalPerson = await ApiHelper.ApiPostAsync<ExternalPerson>(instrument.ExternalId.ToString(), "ExternalPerson/search", accessToken);
                            InstruementDetailsViewModel instruementDetailsViewModel = new InstruementDetailsViewModel()
                            {
                                AccountNo = instrument.AccountNo,
                                BankName = instrument.BankName,
                                Branch = instrument.Branch,
                                ChequeDateString = Formater.FormatDateddMMyyyy(instrument.ChequeDate),
                                ChequeNo = instrument.ChequeNo,
                                DepositDateString = Formater.FormatDateddMMyyyy(instrument.DepositDate),
                                ExternalName = instrument.ExternalId > 0 ? externalPerson.ExternalPersonName : null,
                                TransectionNo = instrument.TransectionNo,
                                Note = instrument.Note,
                                TransferDateString = Formater.FormatDateddMMyyyy(instrument.TransferDate),
                                MobileAccountName = instrument.MobileBankingAccId > 0 ? Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - " +
                                    Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + " - " + mobileBankingAccount.MobileBankingMobileNo : null,
                                AccountName = instrument.BankAccountId > 0 ? bankAccount.AccountName + " - " + bankAccount.AccountNo + " - " + bankAccount.BankName + " - " + bankAccount.BranchName : null,
                            };
                            donationCollectionTableViewModel.InstrumentDetails = instruementDetailsViewModel;
                        }
                        List<DonationPayableViewModel> donationPayableViewModels = new List<DonationPayableViewModel>();
                        List<DonationCollectionDetails> donationCollectionsDetails = await donationCollectionDetailsRepository
                            .FilterListAsync(x => x.DonationCollectionId == donationCollection.Id);
                        foreach (DonationCollectionDetails item in donationCollectionsDetails)
                        {
                            List<DonationPayable> donationPayables = await donationPayableRepository.FilterListAsync(x => x.DonorId == donationCollection.DonorId);
                            decimal totalPaidAmount = 0;
                            if (donationCollectionsDetails.Count > 0)
                            {
                                totalPaidAmount = donationCollectionsDetails.Sum(x => x.Amount);
                            }
                            decimal dueAmount = donationPayables.Sum(x => x.Amount);
                            DonationSetting donationSetting = await donationSettingRepository.GetAsync(item.DonationSettingId);
                            DonationPayableViewModel donationPayableViewModel = new DonationPayableViewModel()
                            {
                                DonationSettingId = donationSetting.Id,
                                DonationName = donationSetting.DonationSettingNo
                                + ' ' + donationHeadRepository.Get(donationSetting.DonationHeadId).DonationHeadName,
                                Payable = dueAmount - item.Amount,
                                PayingAmount = item.Amount,
                                ApplicableTypeId = donationSetting.ApplicableTypeId
                            };
                            donationPayableViewModels.Add(donationPayableViewModel);
                        }
                        donationCollectionTableViewModel.donationPayables = donationPayableViewModels;
                        response.ResponseObj = donationCollectionTableViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Donation Collection!";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDonationCollection(DonationCollectionViewModel model,
        ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    DonationCollection donationCollection = await donationCollectionRepository.GetAsync((long)model.Id);
                    if (donationCollection != null)
                    {
                        List<DonationCollectionDetails> donationCollectionDetails = await donationCollectionDetailsRepository.FilterListAsync(
                                   x => x.DonationCollectionId == donationCollection.Id);
                        List<DonationCollectionDetails> updateAbleData = new List<DonationCollectionDetails>();
                        donationCollection.Status = model.Status > 0 ? (byte)model.Status : donationCollection.Status;
                        foreach (var item in donationCollectionDetails)
                        {
                            item.Status = (byte)model.Status;
                            updateAbleData.Add(item);
                        }
                        if (!string.IsNullOrEmpty(model.ActionName))
                        {
                            (donationCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DonationCollection>(model.ActionName, donationCollection, token);
                        }
                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            await donationCollectionRepository.UpdateAsync(donationCollection);
                            await donationCollectionDetailsRepository.UpdateRangeAsync(updateAbleData);
                            response.ResponseObj = await GetTableData(donationCollection, accessToken);
                            response.Message = AppHelper.GetResponseMessage<DonationCollection>(model.ActionName);
                            transaction.Complete();
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDonationCollectionAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);

                if (id > 0)
                {
                    Donor donor = await donorRepository.GetAsync(id);
                    DonationCollectionAddViewModel donationCollectionAddViewModel = new DonationCollectionAddViewModel();
                    RequestMessage requestMessage1 = new RequestMessage
                    {
                        Content = JsonConvert.SerializeObject(donor.Id)
                    };
                    ResponseMessage responseMessage = new ResponseMessage();
                    await donorBLL.SearchDetails(requestMessage1, responseMessage, token, accessToken);
                    donationCollectionAddViewModel.DonorDetailsViewModel = (DonorDetailsViewModel)responseMessage.ResponseObj;

                    List<Object> CollectionModeList = new List<object>();
                    donationCollectionAddViewModel.BankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                    var keys = Enum.GetValues(typeof(PaymentMode));
                    foreach (var key in keys)
                    {
                        Object listItem = new { name = key.ToString(), id = (int)key };
                        CollectionModeList.Add(listItem);
                    }
                    donationCollectionAddViewModel.CollectionMode = CollectionModeList;

                    List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankAccount/search", accessToken);
                    List<MobileBankingAccountDetailsViewModel> mobileBankingAccountDetailsViewModels = new List<MobileBankingAccountDetailsViewModel>();

                    if (mobileBankingAccounts.Count > 0)
                    {
                        foreach (MobileBankingAccount mobileBankingAccount in mobileBankingAccounts)
                        {
                            MobileBankingAccountDetailsViewModel mobileBankingAccountDetailsViewModel = new MobileBankingAccountDetailsViewModel
                            {
                                Id = mobileBankingAccount.Id,
                                MobileBankingAccTypeName = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType),
                                MobileBankingTypeName = Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType),
                                MobileBankingMobileNo = mobileBankingAccount.MobileBankingMobileNo
                            };
                            mobileBankingAccountDetailsViewModels.Add(mobileBankingAccountDetailsViewModel);
                        }
                    }
                    donationCollectionAddViewModel.MobileBankingAccounts = mobileBankingAccountDetailsViewModels;
                    List<DonationPayable> payables = await donationPayableRepository.FilterListAsync(x => x.DonorId == donor.Id);
                    var donationPayables = payables.GroupBy(x => x.DonationSettingId).ToList();
                    foreach (IEnumerable<DonationPayable> donationPayable in donationPayables)
                    {
                        List<DonationCollectionDetails> donationCollectionsDetails = await donationCollectionDetailsRepository
                            .FilterListAsync(x => x.DonationSettingId == donationPayable.FirstOrDefault().DonationSettingId
                            && x.Status == (byte)TransferStatus.Approved);
                        decimal payableAmount = donationPayable.Sum(x => x.Amount);
                        decimal totalPaidAmount = 0;
                        decimal dueAmount = 0;
                        if (donationCollectionsDetails.Count > 0)
                        {
                            totalPaidAmount = donationCollectionsDetails.Sum(x => x.Amount);
                        }
                        dueAmount = payableAmount - totalPaidAmount;
                        DonationSetting donationSetting = await donationSettingRepository.GetAsync(donationPayable
                            .FirstOrDefault().DonationSettingId);
                        if (donationSetting != null)
                        {
                            DonationPayableViewModel donationPayableViewModel = new DonationPayableViewModel()
                            {
                                DonationSettingId = donationSetting.Id,
                                DonationName = donationSetting.DonationSettingNo
                                    + ' ' + donationHeadRepository.Get(donationSetting.DonationHeadId).DonationHeadName,
                                Payable = dueAmount,
                                PayingAmount = dueAmount,
                                ApplicableTypeId = donationSetting.ApplicableTypeId
                            };
                            donationCollectionAddViewModel.DonationPayableViewModels.Add(donationPayableViewModel);
                        }
                    }
                    response.ResponseObj = donationCollectionAddViewModel;
                }
                else
                {
                    response.Message = "Not found any donor!";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<Donor> GetDonorBySearchKey(string searchKey, UserAuthorization token)
        {
            List<Donor> donors = await DataController.GetActiveDataListAsync<Donor>(token);
            searchKey = searchKey.ToLower();

            foreach (Donor donor in donors)
            {
                List<PropertyInfo> propertyInfos = donor.GetType().GetProperties().ToList();
                foreach (PropertyInfo propertyInfo in propertyInfos)
                {
                    if (propertyInfo.Name == "Name")
                    {
                        string donorName = propertyInfo.GetValue(donor).ToString().ToLower();

                        if (donorName == searchKey)
                        {
                            return donor;
                        }
                    }
                    else if (propertyInfo.Name == "DonorNo")
                    {
                        string donorNo = propertyInfo.GetValue(donor).ToString().ToLower();
                        if (donorNo == searchKey)
                        {
                            return donor;
                        }
                    }
                    else if (propertyInfo.Name == "MobileNo")
                    {
                        string donorMobile = propertyInfo.GetValue(donor).ToString().ToLower();
                        if (donorMobile == searchKey)
                        {
                            return donor;
                        }
                    }
                }
            }
            return null;
        }
    }
}
