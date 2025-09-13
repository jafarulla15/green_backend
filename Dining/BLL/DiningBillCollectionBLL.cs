using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Dining.Common;
using Newtonsoft.Json;

namespace Dining.BLL
{
    public class DiningBillCollectionBLL
    {
        private readonly IRepository<DiningBoarder> diningBoarderRepository;
        private readonly IRepository<DiningBillCollection> diningBillCollectionRepository;
        private readonly IRepository<DiningBill> diningBillRepository;
        private readonly IRepository<DiningBillDetails> diningBillDetailsRepository;
        public DiningBillCollectionBLL(IRepository<DiningBoarder> diningBoarderRepository,
            IRepository<DiningBillCollection> diningBillCollectionRepository, IRepository<DiningBill> diningBillRepository,
            IRepository<DiningBillDetails> diningBillDetailsRepository)
        {
            this.diningBillCollectionRepository = diningBillCollectionRepository;
            this.diningBillRepository = diningBillRepository;
            this.diningBillDetailsRepository = diningBillDetailsRepository;
            this.diningBoarderRepository = diningBoarderRepository;
        }
        public async Task<ResponseMessage> CreateDiningBillCollection(DiningBillCollectionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model.Amount > 0)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<DiningBillCollection>
                        (await diningBillCollectionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                    InstruementViewModel instruementViewModel = model.Instrument == null ? null :
                        JsonConvert.DeserializeObject<InstruementViewModel>(model.Instrument);

                    DiningBillCollection diningBillCollection = new DiningBillCollection();
                    diningBillCollection.Id = codeAndId.Id + 1;
                    diningBillCollection.InstituteId = token.InstituteID;
                    diningBillCollection.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    diningBillCollection.DiningBillCollectionNo = codeAndId.No;
                    diningBillCollection.BoarderId = model.BoarderId;
                    diningBillCollection.PaymentModeId = model.PaymentModeId;
                    diningBillCollection.Note = instruementViewModel == null ? model.Note : instruementViewModel.Note;
                    diningBillCollection.Amount = model.Amount;
                    diningBillCollection.Instrument = model.Instrument;
                    diningBillCollection.CollectionNo = model.CollectionNo;
                    diningBillCollection.CollectionDate = AppHelper.GetDateWithTimeSpan(model.CollectionDate);

                    (diningBillCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningBillCollection>("Create", diningBillCollection, token);
                    if (model.PaymentModeId == (byte)PaymentMode.Cash)
                    {
                        diningBillCollection.Status = (byte)TransferStatus.Approved;
                    }
                    else
                    {
                        diningBillCollection.Status = (byte)TransferStatus.Requested;
                        (diningBillCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningBillCollection>("Request", diningBillCollection, token);
                    }
                    DiningBillCollection result = await diningBillCollectionRepository.AddAsync(diningBillCollection);
                    if (result != null)
                    {
                        if (model.PaymentModeId == (byte)PaymentMode.AccountPayeeCheque)
                        {
                            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                            bankTransfer.Deposit = model.Amount;
                            bankTransfer.RequestBy = token.UserID;
                            bankTransfer.TransferFromForm = (byte)TransferFromForm.DonationCollection;
                            bankTransfer.TransectionDate = AppHelper.GetDateWithTimeSpan(
                                (DateTime)instruementViewModel.TransferDate);
                            bankTransfer.Status = (byte)TransferStatus.Requested;
                            bankTransfer.Note = "This transaction if form dining bill collection with id-" + result.DiningBillCollectionNo;

                            BankTransfer result1 = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);
                            if (result1 != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Dining bill Collection successfully.";
                            }
                            else
                            {
                                await diningBillCollectionRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to donate.";
                            }
                        }
                        else if (model.PaymentModeId == (byte)PaymentMode.DepositeToBank)
                        {
                            BankTransferViewModel bankTransfer = new BankTransferViewModel();

                            bankTransfer.BankAccountId = (long)instruementViewModel.BankAccountId;
                            bankTransfer.Deposit = model.Amount;
                            bankTransfer.RequestBy = token.UserID;
                            bankTransfer.TransectionDate = AppHelper.GetDateWithTimeSpan(
                                (DateTime)instruementViewModel.DepositDate);
                            bankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                            bankTransfer.TransferFromForm = (byte)TransferFromForm.DonationCollection;
                            bankTransfer.Status = (byte)TransferStatus.Requested;
                            bankTransfer.Note = "This transaction if form dining bill collection with id-" + result.DiningBillCollectionNo;

                            BankTransfer result2 = await ApiHelper.ApiPostAsync<BankTransfer>(bankTransfer.ToString(), "BankTransfer/save", accessToken);
                            if (result2 != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Dining bill collection successfully.";
                            }
                            else
                            {
                                await diningBillCollectionRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to donate.";
                            }
                        }
                        else if (model.PaymentModeId == (byte)PaymentMode.MobileBanking)
                        {
                            MobileBankTransferViewModel mobileBankTransfer = new MobileBankTransferViewModel();

                            mobileBankTransfer.MobileBankingAccId = (long)instruementViewModel.MobileBankingAccId;
                            mobileBankTransfer.TransectionNo = instruementViewModel.TransectionNo;
                            mobileBankTransfer.Deposit = model.Amount;
                            mobileBankTransfer.RequestBy = token.UserID;
                            mobileBankTransfer.TransectionDate = AppHelper.GetDateWithTimeSpan(
                                (DateTime)instruementViewModel.TransferDate);
                            mobileBankTransfer.TransferFrom = (byte)TransferFromForm.DonationCollection;
                            mobileBankTransfer.Status = (byte)TransferStatus.Requested;
                            mobileBankTransfer.Note = "This transaction if form dining bill collection with id-" + result.DiningBillCollectionNo;

                            MobileBankingTransfer result3 = await ApiHelper.ApiPostAsync<MobileBankingTransfer>(mobileBankTransfer.ToString(), "MobileBankTransfer/save", accessToken);
                            if (result3 != null)
                            {
                                response.StatusCode = (byte)StatusCode.Success;
                                response.Message = "Dining Bill Collection successfully.";
                            }
                            else
                            {
                                await diningBillCollectionRepository.DeleteAsync(result);
                                response.StatusCode = (byte)StatusCode.Failed;
                                response.Message = "Failed to donate.";
                            }
                        }
                        else
                        {
                            DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(diningBillCollection.BoarderId);
                            string collectionDetails = String.Empty;
                            IDictionary<string, string> messages = new Dictionary<string, string>();

                            if (diningBoarder.PersonTypeId == (byte)PersonType.Student)
                            {
                                Student student = await ApiHelper.ApiPostAsync<Student>(diningBoarder.PersonId.ToString(), "Student/search", accessToken);

                                collectionDetails = " successfully paid amount " + diningBillCollection.Amount.ToString("N2") + " for dining bill on "
                                    + Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate) + ".\n-" + token.InstituteName;
                                await MessengerHelper.RequestToSendSMS<Student>(14, student, messages, (byte)MessageSendTo.Student, accessToken);
                                //-----------await studentsBLL.SendMessage(14, student, token, collectionDetails);
                            }
                            else if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
                            {
                                Employee employee = await ApiHelper.ApiPostAsync<Employee>(diningBoarder.PersonId.ToString(), "Employee/search", accessToken);

                                collectionDetails = "Dear " + employee.EmployeeName + ",\n" + "You have successfully paid amount " + diningBillCollection.Amount.ToString("N2") + " for dining bill on "
                                    + Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate) + ".\n-" + token.InstituteName;
                                messages.Add("MobileNo", collectionDetails);
                                await MessengerHelper.RequestToSendSMS<Employee>(14, employee, messages, (byte)MessageSendTo.Employee, accessToken);
                                //await MessengerHelper.SendMobileMessage<Employee>(14, token, messages, employee);
                            }
                            else
                            {
                                NonEmployee nonEmployee = await ApiHelper.ApiPostAsync<NonEmployee>(diningBoarder.PersonId.ToString(), "NonEmployee/search", accessToken);
                                collectionDetails = "Dear " + diningBoarder.BoarderName + ",\n" + "You have successfully paid amount " + diningBillCollection.Amount.ToString("N2") + " for dining bill on "
                                    + Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate) + ".\n-" + token.InstituteName;
                                messages.Add("MobileNo", collectionDetails);
                                await MessengerHelper.RequestToSendSMS<NonEmployee>(14, nonEmployee, messages, (byte)MessageSendTo.ExternalDiningBoarder, accessToken);
                                //await MessengerHelper.SendMobileMessage<DiningBoarderExternal>(14, token, messages, boarderExternal);
                            }
                            response.StatusCode = (byte)StatusCode.Success;
                            response.Message = "Dining Bill Collection successfully.";
                        }
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Dining Bill Collection save failed.";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Dining Bill Collection! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateDiningBillCollection(DiningBillCollectionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                DiningBillCollection diningBillCollection = await diningBillCollectionRepository.GetAsync((long)model.Id);
                DiningBillCollection oldDiningBillCollection = HistoryDetector.CloneObject<DiningBillCollection>(diningBillCollection);
                if (diningBillCollection != null)
                {
                    bool isChanges = false;
                    diningBillCollection.Status = model.Status > 0 ? (byte)model.Status : diningBillCollection.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (diningBillCollection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<DiningBillCollection>(model.ActionName, diningBillCollection, token);
                    }
                    else
                    {
                        diningBillCollection.BoarderId = model.BoarderId;
                        diningBillCollection.PaymentModeId = model.PaymentModeId;
                        diningBillCollection.Note = model.Note;
                        diningBillCollection.Amount = model.Amount;
                        diningBillCollection.Instrument = model.Instrument;
                        diningBillCollection.CollectionNo = model.CollectionNo;

                        diningBillCollection = HistoryDetector.ObjectChangeDetector<DiningBillCollection>
                            (oldDiningBillCollection, diningBillCollection, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        DiningBillCollection result = await diningBillCollectionRepository.UpdateAsync(diningBillCollection);
                        response.ResponseObj = await GetTableData(result, accessToken);
                        response.Message = AppHelper.GetResponseMessage<DiningBillCollection>(model.ActionName);
                    }
                }
                else
                {
                    response.Message = "Not found any data with id: " + model.DiningBillCollectionNo;
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Dining Bill Collection! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteDiningBillCollection(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningBillCollection diningBillCollection = await diningBillCollectionRepository.GetAsync(id);
                    if (diningBillCollection != null && DataController.IsReturnable(diningBillCollection, token))
                    {
                        DiningBillCollection result = await diningBillCollectionRepository.DeleteAsync(diningBillCollection);
                        if (result != null)
                        {
                            response.Message = "Dining Bill Collection Deleted Succesfully with id: " + diningBillCollection.DiningBillCollectionNo;
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = await GetTableData(result, accessToken);
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Dining Bill Collection";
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
        public async Task<ResponseMessage> searchDiningBillCollectionForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<DiningBillCollection> diningBillCollections, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<DiningBillCollection>("CollectionDate", request.Content, token);
                List<DiningBillCollectionTableData> diningBillCollectionTableData = new List<DiningBillCollectionTableData>();

                if (diningBillCollections.Count > 0)
                {
                    foreach (DiningBillCollection diningBillCollection in diningBillCollections)
                    {
                        diningBillCollectionTableData.Add(await GetTableData(diningBillCollection, accessToken));
                    }
                    if (diningBillCollections != null)
                    {
                        response.ResponseObj = new { data = diningBillCollectionTableData, monthYearSelector };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found any Dining Bill Collection";
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<DiningBillCollectionTableData> GetTableData(DiningBillCollection diningBillCollection, string accessToken)
        {
            UserViewModel user = await ApiHelper.ApiPostAsync<UserViewModel>(diningBillCollection.ObjActionHistory.CreatedBy.ToString(), "User/search", accessToken);

            DiningBillCollectionTableData diningBillCollectionTableData = new DiningBillCollectionTableData
            {
                Id = diningBillCollection.Id,
                DiningBillCollectionNo = diningBillCollection.DiningBillCollectionNo,
                BoarderId = diningBillCollection.BoarderId,
                PaymentModeId = diningBillCollection.PaymentModeId,
                Note = diningBillCollection.Note,
                Amount = diningBillCollection.Amount,
                Instrument = diningBillCollection.Instrument,
                CollectionDate = diningBillCollection.CollectionDate,
                CollectionDateString = Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate),
                InstituteId = diningBillCollection.InstituteId,
                CampusId = diningBillCollection.CampusId,
                Status = diningBillCollection.Status,
                StatusName = Formater.GetEnumValueDescription<TransferStatus>(diningBillCollection.Status),
                RequestByString = diningBillCollection.ObjActionHistory.CreatedBy > 0 ? user.FullName : "N/A",
                RequestedBy = diningBillCollection.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(diningBillCollection.ActionHistory)
            };
            DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(diningBillCollection.BoarderId);
            diningBillCollectionTableData.BoarderName = diningBoarder.BoarderName;
            return diningBillCollectionTableData;
        }
        public async Task<ResponseMessage> SearchDiningBillCollection(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    DiningBillCollection diningBillCollection = await diningBillCollectionRepository.GetAsync(id);
                    if (diningBillCollection != null && DataController.IsReturnable(diningBillCollection, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningBillCollection;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<DiningBillCollection> diningBillCollections = await DataController.GetDataList<DiningBillCollection>(token);
                    if (diningBillCollections.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = diningBillCollections;
                    }
                    else
                    {
                        response.Message = "Not found any Dining Bill Collection";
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
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    DiningBillCollection diningBillCollection = await diningBillCollectionRepository.GetAsync(id);

                    if (diningBillCollection != null)
                    {
                        DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(diningBillCollection.BoarderId);
                        DiningBillCollectionDetailsViewModel diningBillCollectionDetailsViewModel = new DiningBillCollectionDetailsViewModel
                        {
                            Id = diningBillCollection.Id,
                            DiningBillCollectionNo = diningBillCollection.DiningBillCollectionNo,
                            BoarderId = diningBillCollection.BoarderId,
                            BorderName = diningBoarder.BoarderName,
                            PaymentModeName = Formater.GetEnumValueDescription<PaymentMode>(diningBillCollection.PaymentModeId),
                            BoarderNo = diningBoarderRepository.Get(diningBillCollection.BoarderId).DiningBoarderNo,
                            Note = diningBillCollection.Note,
                            Amount = diningBillCollection.Amount,
                            CollectionDateString = Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate),
                            Status = diningBillCollection.Status,
                            CollectionNo = diningBillCollection.CollectionNo,
                            ActionHistory = await HistoryDetector.GetHistory(diningBillCollection.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(diningBillCollection.Status)
                        };
                        if (diningBillCollection.Instrument != null)
                        {
                            InstruementViewModel instrument = JsonConvert.DeserializeObject<InstruementViewModel>(diningBillCollection.Instrument);

                            BankAccount bankAccount = await ApiHelper.ApiPostAsync<BankAccount>(instrument.BankAccountId.ToString(), "BankAccount/search", accessToken);

                            MobileBankingAccount mobileBankingAccount = await ApiHelper.ApiPostAsync<MobileBankingAccount>(instrument.MobileBankingAccId.ToString(), "MobileBankingAccount/search", accessToken);
                            ExternalPerson externalPerson = null;
                            if (instrument.ExternalId > 0)
                            {
                                externalPerson = await ApiHelper.ApiPostAsync<ExternalPerson>(instrument.ExternalId.ToString(), "ExternalPerson/search", accessToken);
                            }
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
                            diningBillCollectionDetailsViewModel.InstrumentDetails = instruementDetailsViewModel;
                        }
                        //List<DiningBillCollectionDetails> billCollectionDetails = await diningBillCollectionDetailsRepository
                        //    .FilterListAsync(x => x.DiningBillCollectionId == diningBillCollection.Id);
                        //List<DiningBillDetailsViewModel> diningBillDetailsViewModels = new List<DiningBillDetailsViewModel>();
                        //List<DiningBillCollection> diningBillCollections = await diningBillCollectionRepository.FilterListAsync(x =>
                        //    x.BoarderId == diningBillCollection.BoarderId && x.ObjActionHistory.CreatedDate < diningBillCollection.ObjActionHistory.CreatedDate);

                        //foreach (DiningBillCollectionDetails item in billCollectionDetails)
                        //{

                        //    DiningBill diningBill = await diningBillRepository.GetAsync(item.DiningBillId);
                        //    DiningBillDetails diningBillDetails = await diningBillDetailsRepository.FilterOneAsync(x =>
                        //        x.DiningBillId == item.DiningBillId && x.BoarderId == diningBillCollection.BoarderId);

                        //    var previousBillCollection = await diningBillCollectionDetailsRepository.FilterListAsync(x =>
                        //        x.DiningBillId == diningBill.Id && diningBillCollections.Select(y => y.Id).Contains(x.DiningBillCollectionId));

                        //    DiningBillDetailsViewModel diningBillDetailsViewModel = new DiningBillDetailsViewModel
                        //    {
                        //        DiningBillNo = diningBill.DiningBillNo,
                        //        BillMonth = diningBill.BillMonth,
                        //        BoarderId = diningBillCollection.BoarderId,
                        //        MealRate = diningBill.MealRate != null ? (decimal)diningBill.MealRate : 0,
                        //        TotalMeal = diningBillDetails != null ? diningBillDetails.TotalMeal : 0,
                        //        TotalBill = diningBillDetails != null ? diningBillDetails.TotalBill : 0,
                        //        Amount = item.Amount,
                        //        BillForMonthName = Formater.GetMonthName(diningBill.BillMonth)
                        //        + " - " + diningBill.BillMonth.Year,
                        //        TotalPaidAmount = item.Amount,
                        //        TotalPayableAmount = (diningBillDetails != null ? diningBillDetails.TotalBill : 0) - item.Amount
                        //    };
                        //    if (previousBillCollection.Count > 0)
                        //    {
                        //        diningBillDetailsViewModel.TotalBill = diningBillDetailsViewModel.TotalBill - previousBillCollection.Sum(x => x.Amount);
                        //        diningBillDetailsViewModel.TotalPayableAmount = diningBillDetailsViewModel.TotalBill - diningBillDetailsViewModel.TotalPaidAmount;
                        //    }
                        //    diningBillDetailsViewModels.Add(diningBillDetailsViewModel);
                        //};
                        ////diningBillCollectionDetailsViewModel.TotalPaidAmount = diningBillDetailsViewModels.Sum(x => x.Amount);
                        ////diningBillCollectionDetailsViewModel.TotalPayableAmount = diningBillDetailsViewModels.Sum(x => x.TotalBill) - diningBillCollectionDetailsViewModel.TotalPaidAmount;
                        //diningBillCollectionDetailsViewModel.DiningBillDetails = diningBillDetailsViewModels;
                        response.ResponseObj = diningBillCollectionDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Dining Bill Collection";
                }
            }

            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDiningBillCollectionAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);

                DiningBoarder diningBoarder = await diningBoarderRepository.GetAsync(id);
                if (diningBoarder != null && DataController.IsReturnable(diningBoarder, token))
                {
                    DiningBillCollectionAddViewModel diningBillCollectionAddViewModel = new DiningBillCollectionAddViewModel();
                    var details = await GetBorderDetails(diningBoarder, accessToken);
                    diningBillCollectionAddViewModel.DiningBorderDetails = details;

                    List<Object> CollectionModeList = new List<object>();
                    diningBillCollectionAddViewModel.BankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                    var keys = Enum.GetValues(typeof(PaymentMode));
                    foreach (var key in keys)
                    {
                        Object listItem = new { name = key.ToString(), id = (int)key };
                        CollectionModeList.Add(listItem);
                    }
                    diningBillCollectionAddViewModel.CollectionMode = CollectionModeList;

                    List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankingAccount/search", accessToken);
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
                    diningBillCollectionAddViewModel.MobileBankingAccounts = mobileBankingAccountDetailsViewModels;
                    List<DiningBillDetails> diningBillDetails = await diningBillDetailsRepository.FilterListAsync(x =>
                        x.BoarderId == diningBoarder.Id);
                    List<DiningBill> diningBills = await diningBillRepository.FilterListAsync(x =>
                       diningBillDetails.Select(y => y.DiningBillId).Contains(x.Id) || (
                       x.InstituteId == diningBoarder.InstituteId && x.CampusId == diningBoarder.CampusId
                       && x.MealRate == null));
                    List<DiningBillCollection> diningBillCollections = await diningBillCollectionRepository
                        .FilterListAsync(x => x.BoarderId == diningBoarder.Id);
                    decimal payableAmount = diningBillDetails.Sum(x => x.TotalBill);
                    decimal totalPaidAmount = 0;
                    decimal dueAmount = 0;
                    if (diningBillCollections.Count > 0)
                    {
                        totalPaidAmount = diningBillCollections.Sum(x => x.Amount);
                    }
                    dueAmount = payableAmount - totalPaidAmount;
                    DiningBillPayableViewModel diningBillPayableViewModel = new DiningBillPayableViewModel()
                    {
                        DueAmount = dueAmount,
                        Payable = dueAmount,
                        PayingAmount = 0
                    };
                    diningBillCollectionAddViewModel.DiningBillPayable.Add(diningBillPayableViewModel);
                    //foreach (DiningBill diningBill in diningBills)
                    //{
                    //    List<DiningBillCollectionDetails> diningBillCollectionDetails = await diningBillCollectionDetailsRepository
                    //        .FilterListAsync(x => x.DiningBillId == diningBill.Id && x.BoarderId == diningBoarder.Id);
                    //    decimal payableAmount = diningBillDetails.FindAll(x => x.DiningBillId == diningBill.Id).Sum(x => x.TotalBill);
                    //    decimal totalPaidAmount = 0;
                    //    decimal dueAmount = 0;
                    //    if (diningBillCollectionDetails.Count > 0)
                    //    {
                    //        totalPaidAmount = diningBillCollectionDetails.Sum(x => x.Amount);
                    //    }
                    //    dueAmount = payableAmount - totalPaidAmount;
                    //    DiningBillPayableViewModel diningBillPayableViewModel = new DiningBillPayableViewModel()
                    //    {
                    //        DiningBillId = diningBill.Id,
                    //        MonthName = diningBill.BillMonth.ToString("MMMM") + ' ' + diningBill.BillMonth.Year,
                    //        Payable = dueAmount,
                    //        PayingAmount = dueAmount
                    //    };
                    //    diningBillCollectionAddViewModel.DiningBillPayable.Add(diningBillPayableViewModel);
                    //}
                    response.ResponseObj = diningBillCollectionAddViewModel;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found! The boarder may not active.";
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<DiningBoarderDetailsViewModel> GetBorderDetails(DiningBoarder diningBoarder, string accessToken)
        {
            EmployeeFullDetailsViewModel employeeFullDetails = null;
            StudentFullDetailsViewModel studentFullDetails = null;
            NonEmployee nonEmployee = null;
            CampusesDetailsViewModel campusesDetails = null;
            if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
            {
                employeeFullDetails = await ApiHelper.ApiPostAsync<EmployeeFullDetailsViewModel>(diningBoarder.PersonId.ToString(), "Employee/searchDetails", accessToken);
            }
            else if (diningBoarder.PersonTypeId == (byte)PersonType.Student)
            {
                studentFullDetails = await ApiHelper.ApiPostAsync<StudentFullDetailsViewModel>(diningBoarder.PersonId.ToString(), "Student/searchDetails", accessToken);
            }
            else
            {
                campusesDetails = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(diningBoarder.CampusId.ToString(), "Campuses/searchDetails", accessToken);
            }
            DiningBoarderDetailsViewModel diningBoarderDetailsViewModel = new DiningBoarderDetailsViewModel
            {
                DiningBoarderNo = diningBoarder.DiningBoarderNo,
                Id = diningBoarder.Id,
                CampusId = diningBoarder.CampusId,
                CampusName = employeeFullDetails != null ? employeeFullDetails.Employee.CampusName : studentFullDetails != null ?
                    studentFullDetails.studentDetais.CampusName : campusesDetails.CampusName,
                PersonTypeId = diningBoarder.PersonTypeId,
                PersonTypeName = Enum.GetName(typeof(PersonType), diningBoarder.PersonTypeId),
                EnrollmentDate = diningBoarder.EnrollmentDate,
                PersonId = diningBoarder.PersonId
            };
            if (diningBoarder.PersonId != null)
            {
                if (diningBoarder.PersonTypeId == (byte)PersonType.Employee)
                {
                    diningBoarderDetailsViewModel.BoarderName = employeeFullDetails.Employee.EmployeeName;
                    diningBoarderDetailsViewModel.FathersName = employeeFullDetails.BasicInfo.FathersName;
                    diningBoarderDetailsViewModel.DesignationName = employeeFullDetails.Employee.DesignationName;
                    diningBoarderDetailsViewModel.Mobile = employeeFullDetails.Employee.MobileNo;
                    EmployeeAddressViewModel employeeAddressViewModel = new EmployeeAddressViewModel
                    {
                        PresentVillageHouse = employeeFullDetails.Address.PresentVillageHouse,
                        PresentRoadBlockSector = employeeFullDetails.Address.PresentRoadBlockSector,
                        PresentPostOffice = employeeFullDetails.Address.PresentPostOffice,
                        PresentPostCode = employeeFullDetails.Address.PresentPostCode,
                        PresentUpazila = employeeFullDetails.Address.PresentUpazila,
                        PresentDistrict = employeeFullDetails.Address.PresentDistrict,
                        PermanentVillageHouse = employeeFullDetails.Address.PermanentVillageHouse,
                        PermanentDistrict = employeeFullDetails.Address.PermanentDistrict,
                        PermanentRoadBlockSector = employeeFullDetails.Address.PermanentRoadBlockSector,
                        PermanentUpazila = employeeFullDetails.Address.PermanentUpazila,
                        PermanentPostCode = employeeFullDetails.Address.PermanentPostCode,
                        PermanentPostOffice = employeeFullDetails.Address.PermanentPostOffice
                    };

                    diningBoarderDetailsViewModel.Address = $"{employeeAddressViewModel.PresentDistrict}, " +
                        $"{employeeAddressViewModel.PresentUpazila}, {employeeAddressViewModel.PresentPostOffice} - " +
                        $"{employeeAddressViewModel.PresentPostCode} {employeeAddressViewModel.PresentVillageHouse} - " +
                        $"{employeeAddressViewModel.PresentRoadBlockSector}";
                }
                else if (diningBoarder.PersonTypeId == (byte)PersonType.Student)
                {
                    diningBoarderDetailsViewModel.BoarderName = studentFullDetails.studentDetais.StudentName;
                    diningBoarderDetailsViewModel.FathersName = studentFullDetails.studentBasic.FatherName;
                    diningBoarderDetailsViewModel.ClassName = studentFullDetails.studentDetais.ClassName;
                    diningBoarderDetailsViewModel.Mobile = studentFullDetails.studentDetais.MobileNo;
                    StudentAddressDetailsViewModel studentAddressDetailsViewModel = new StudentAddressDetailsViewModel
                    {
                        PermanentDistrictName = studentFullDetails.studentAddress.PermanentDistrictName,
                        PermanentPostCode = studentFullDetails.studentAddress.PermanentPostCode,
                        PermanentPostOfficeName = studentFullDetails.studentAddress.PermanentPostOfficeName,
                        PermanentUpazilaName = studentFullDetails.studentAddress.PermanentUpazilaName,
                        PermanentRoadBlockSector = studentFullDetails.studentAddress.PermanentRoadBlockSector,
                        PermanentVillageHouse = studentFullDetails.studentAddress.PermanentVillageHouse,
                        PresentDistrictName = studentFullDetails.studentAddress.PresentDistrictName,
                        PresentPostCode = studentFullDetails.studentAddress.PresentPostCode,
                        PresentPostOfficeName = studentFullDetails.studentAddress.PresentPostOfficeName,
                        PresentRoadBlockSector = studentFullDetails.studentAddress.PresentRoadBlockSector,
                        PresentUpazilaName = studentFullDetails.studentAddress.PresentUpazilaName,
                        PresentVillageHouse = studentFullDetails.studentAddress.PresentVillageHouse
                    };
                    diningBoarderDetailsViewModel.Address = $"{studentAddressDetailsViewModel.PresentDistrictName}, " +
                        $"{studentAddressDetailsViewModel.PresentUpazilaName}, {studentAddressDetailsViewModel.PresentPostOfficeName} - " +
                        $"{studentAddressDetailsViewModel.PresentPostCode} {studentAddressDetailsViewModel.PresentVillageHouse} - " +
                        $"{studentAddressDetailsViewModel.PresentRoadBlockSector}";
                }
                else
                {
                    nonEmployee = await ApiHelper.ApiPostAsync<NonEmployee>(diningBoarder.PersonId.ToString(), "NonEmployee/search", accessToken);
                    diningBoarderDetailsViewModel.BoarderName = nonEmployee.Name;
                    diningBoarderDetailsViewModel.FathersName = nonEmployee.FathersName;
                    diningBoarderDetailsViewModel.Mobile = nonEmployee.MobileNo;

                    string content = (byte)CommonData.lstDistricts + ", " + (byte)CommonData.lstPostOffices + ", " + (byte)CommonData.lstUpazilas;
                    CommonDataListViewModel dataList = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);

                    StudentAddressDetailsViewModel model = new StudentAddressDetailsViewModel
                    {
                        PresentDistrictName = dataList.lstDistricts.Find(x => x.Id == nonEmployee.PresentDistrict).DistrictName,
                        PresentPostOfficeName = dataList.lstPostOffices.Find(x => x.Id == nonEmployee.PresentPostOffice).PostOfficeName,
                        PresentUpazilaName = dataList.lstUpazilas.Find(x => x.Id == nonEmployee.PresentUpazila).UpazilaName,
                    };
                    diningBoarderDetailsViewModel.Address = $"{model.PresentDistrictName}, " + $"{model.PresentUpazilaName}," +
                        $" {model.PresentPostOfficeName} - " + $"{nonEmployee.PresentPostCode} {nonEmployee.PresentVillageHouse} - " +
                        $"{nonEmployee.PresentRoadBlockSector}";
                }
            }
            else
            {
                //external boarder details code
            }
            return diningBoarderDetailsViewModel;
        }
    }
}
