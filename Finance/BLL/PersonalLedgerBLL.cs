using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace Finance.BLL
{
    public class PersonalLedgerBLL
    {
        public readonly IRepository<InitialValue> initialValueRepository;
        public readonly IRepository<BankTransfer> bankTransferRepository;
        public readonly IRepository<MobileBankingTransfer> mobileBankingTransferRepository;
        public readonly IRepository<InternalTransfer> internalTransferRepository;
        public readonly IRepository<ExternalTransfer> externalTransferRepository;
        public readonly IRepository<FixedExpense> fixedExpenseRepository;
        public readonly IRepository<FixedExpensePayable> fixedExpensePayableRepository;
        public readonly IRepository<InitialValueDetails> initialValueDetailsRepository;
        public readonly IRepository<BankAccount> bankAccountRepository;
        public readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
        public readonly IRepository<ExternalPerson> externalPersonRepository;
        public readonly IRepository<ServiceProviders> serviceProviderRepository;
        public readonly IRepository<ExpenseHead> expenseHeadRepository;
        public readonly IRepository<SupplierCompany> supplierCompanyRepository;
        public readonly IRepository<ExpenseVoucher> expenseVoucherRepository;

        public PersonalLedgerBLL(IRepository<InitialValue> initialValueRepository, IRepository<BankTransfer> bankTransferRepository,
            IRepository<MobileBankingTransfer> mobileBankingTransferRepository, IRepository<InternalTransfer> internalTransferRepository,
            IRepository<ExternalTransfer> externalTransferRepository, IRepository<BankAccount> bankAccountRepository,
            IRepository<FixedExpense> fixedExpenseRepository, IRepository<FixedExpensePayable> fixedExpensePayableRepository,
            IRepository<InitialValueDetails> initialValueDetailsRepository, IRepository<MobileBankingAccount> mobileBankingAccountRepository,
            IRepository<ExternalPerson> externalPersonRepository, IRepository<ServiceProviders> serviceProviderRepository,
            IRepository<ExpenseHead> expenseHeadRepository, IRepository<SupplierCompany> supplierCompanyRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository)
        {
            this.initialValueRepository = initialValueRepository;
            this.bankTransferRepository = bankTransferRepository;
            this.mobileBankingTransferRepository = mobileBankingTransferRepository;
            this.internalTransferRepository = internalTransferRepository;
            this.externalTransferRepository = externalTransferRepository;
            this.fixedExpenseRepository = fixedExpenseRepository;
            this.fixedExpensePayableRepository = fixedExpensePayableRepository;
            this.initialValueDetailsRepository = initialValueDetailsRepository;
            this.bankAccountRepository = bankAccountRepository;
            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
            this.externalPersonRepository = externalPersonRepository;
            this.serviceProviderRepository = serviceProviderRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.supplierCompanyRepository = supplierCompanyRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
        }
        public async Task<ResponseMessage> GetPersonalLedger(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var setting = new { personId = 0, formDate = DateTime.UtcNow, toDate = DateTime.UtcNow };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                DateTime searchKeyFromDate = searchKey.formDate.Date;
                DateTime searchKeyToDate = searchKey.toDate.Date;
                var personId = (long)searchKey.personId;

                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                UserViewModel user = users.Find(x => x.Id == personId);
                if (user != null)
                {
                    string personName = user.FullName;

                    //Dining
                    ReportingDataFromDiningViewModel diningData = await ApiHelper.ApiPostAsync<ReportingDataFromDiningViewModel>(request.Content, "DiningCommonOperation/personalLedgerData", accessToken);

                    //Donation
                    ReportingDataFromDonationViewModel donationData = await ApiHelper.ApiPostAsync<ReportingDataFromDonationViewModel>(request.Content, "DonationCommonOperation/personalLedgerData", accessToken);

                    //Education
                    ReportingDataFromEducationViewModel educationData = await ApiHelper.ApiPostAsync<ReportingDataFromEducationViewModel>(request.Content, "EducationCommonOperation/personalLedgerData", accessToken);

                    List<PersonalLedgerViewModel> personalLedgerViewModels = new List<PersonalLedgerViewModel>();

                    List<InitialValue> initialValues = await initialValueRepository.FilterListAsync(x => x.Status == (byte)Status.Active
                            && x.Date.Date <= searchKeyToDate && x.InitialValueType == (byte)InitialValueType.InternalTransfer
                            && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                    List<InitialValueDetails> initialValuesDetails = new List<InitialValueDetails>();
                    foreach (InitialValue initialValue in initialValues)
                    {
                        initialValuesDetails.AddRange(await initialValueDetailsRepository
                            .FilterListAsync(x => x.InitialValueId == initialValue.Id && x.PersonId == personId));
                    }

                    List<BankTransfer> bankTransfers = await bankTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransectionDate.Date <= searchKeyToDate
                    && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested) && x.RequestBy == personId);

                    List<MobileBankingTransfer> mobileBankingTransfers = await mobileBankingTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransectionDate.Date <= searchKeyToDate
                    && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                    mobileBankingTransfers = mobileBankingTransfers.FindAll(x => x.ObjActionHistory.RequestedBy == personId);

                    List<InternalTransfer> internalTransfers = await internalTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransferDate.Date <= searchKeyToDate
                    && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested)
                    && (x.SentBy == personId || x.SentTo == personId));

                    List<ExternalTransfer> externalTransfers = await externalTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransferDate.Date <=
                    searchKeyToDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));
                    externalTransfers = externalTransfers.FindAll(x => x.ObjActionHistory.RequestedBy == personId);

                    List<ExpenseVoucher> expenseVouchers = await expenseVoucherRepository.FilterListAsync
                        (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && (x.Status == (byte)ExpenseVoucherStatus.Approved
                        || x.Status == (byte)ExpenseVoucherStatus.Submitted || x.Status == (byte)ExpenseVoucherStatus.Audited));
                    expenseVouchers = expenseVouchers.FindAll(x => x.ObjActionHistory.SubmittedDate != null
                        && ((DateTime)x.ObjActionHistory.SubmittedDate).Date <= searchKeyToDate && x.ObjActionHistory.SubmittedBy == personId);

                    foreach (InitialValueDetails item in initialValuesDetails)
                    {
                        InitialValue initialValue = await initialValueRepository.GetAsync(item.InitialValueId);
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = initialValue.Id,
                            TransactionId = initialValue.InitialValueNo,
                            Date = initialValue.Date,
                            DateString = Formater.FormatDateddMMyyyy(initialValue.Date),
                            Status = Formater.GetEnumValueDescription<Status>(initialValue.Status),
                            Type = (byte)PersonalLedgerDataType.InitialValue
                        };
                        if (item.RecieveAmount > 0)
                        {
                            personalLedgerViewModel.Received = (decimal)item.RecieveAmount;
                            personalLedgerViewModel.Description = $"Received as initial value by {user.FullName} ({initialValue.Note})";
                        }
                        else
                        {
                            personalLedgerViewModel.Paid = (decimal)item.PaidAmount;
                            personalLedgerViewModel.Description = $"Paid as initial value ({initialValue.Note})";
                        }
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }

                    foreach (BankTransfer bankTransfer in bankTransfers)
                    {
                        BankAccount bankAccount = await bankAccountRepository.GetAsync(bankTransfer.BankAccountId);
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = bankTransfer.Id,
                            TransactionId = bankTransfer.BankTransferNo,
                            Date = bankTransfer.TransectionDate,
                            DateString = Formater.FormatDateddMMyyyy(bankTransfer.TransectionDate),
                            Status = Formater.GetEnumValueDescription<TransferStatus>(bankTransfer.Status),
                            Type = (byte)PersonalLedgerDataType.BankTransfer
                        };
                        if (bankTransfer.Withdraw > 0)
                        {
                            personalLedgerViewModel.Received = (decimal)bankTransfer.Withdraw;
                            personalLedgerViewModel.Description = "Withdrawn form "
                                + bankAccount.AccountName + " - " + bankAccount.AccountNo
                                + " - " + bankAccount.BankName + ", " + bankAccount.BranchName + $" as bank transfer ({bankTransfer.Note})";
                        }
                        else
                        {
                            personalLedgerViewModel.Paid = (decimal)bankTransfer.Deposit;
                            personalLedgerViewModel.Description = "Deposited to "
                                + bankAccount.AccountName + " - " + bankAccount.AccountNo
                                + " - " + bankAccount.BankName + ", " + bankAccount.BranchName + $" as bank transfer ({bankTransfer.Note})";
                        }
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }
                    foreach (MobileBankingTransfer mobileBankingTransfer in mobileBankingTransfers)
                    {
                        MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(mobileBankingTransfer.MobileBankingAccId);
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = mobileBankingTransfer.Id,
                            TransactionId = mobileBankingTransfer.MobileBankingTransferNo,
                            Date = mobileBankingTransfer.TransectionDate,
                            DateString = Formater.FormatDateddMMyyyy(mobileBankingTransfer.TransectionDate),
                            Status = Formater.GetEnumValueDescription<TransferStatus>(mobileBankingTransfer.Status),
                            Type = (byte)PersonalLedgerDataType.MobileBankingTransfer
                        };
                        if (mobileBankingTransfer.Withdraw > 0)
                        {
                            personalLedgerViewModel.Received = (decimal)mobileBankingTransfer.Withdraw;
                            personalLedgerViewModel.Description = "Withdrawn form "
                                + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                                + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                                + mobileBankingAccount.MobileBankingMobileNo + $" as Mobile bank transfer ({mobileBankingTransfer.Note})";
                        }
                        else
                        {
                            personalLedgerViewModel.Paid = (decimal)mobileBankingTransfer.Deposit;
                            personalLedgerViewModel.Description = "Deposited to "
                                + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                                + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                                + mobileBankingAccount.MobileBankingMobileNo + $" as Mobile bank transfer ({mobileBankingTransfer.Note})";
                        }
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }
                    foreach (InternalTransfer internalTransfer in internalTransfers)
                    {
                        string sentByName = users.Find(x => x.Id == internalTransfer.SentBy).FullName;
                        string sentToName = users.Find(x => x.Id == internalTransfer.SentTo).FullName;
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = internalTransfer.Id,
                            TransactionId = internalTransfer.InternalTransferNo,
                            Date = internalTransfer.TransferDate,
                            DateString = Formater.FormatDateddMMyyyy(internalTransfer.TransferDate),
                            Status = Formater.GetEnumValueDescription<TransferStatus>(internalTransfer.Status),
                            Type = (byte)PersonalLedgerDataType.InternalTransfer
                        };
                        if (internalTransfer.SentBy == personId)
                        {
                            personalLedgerViewModel.Paid = internalTransfer.Amount;
                            personalLedgerViewModel.Description = "Paid to "
                                + sentToName + $" as internal transfer ({internalTransfer.Note})";
                        }
                        else if (internalTransfer.SentTo == personId)
                        {
                            personalLedgerViewModel.Received = internalTransfer.Amount;
                            personalLedgerViewModel.Description = "Received form "
                                + sentByName + $" as internal transfer ({internalTransfer.Note})";
                        }
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }
                    foreach (ExternalTransfer externalTransfer in externalTransfers)
                    {
                        ExternalPerson externalPerson = null;
                        SupplierCompany supplier = null;
                        if (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson)
                        {
                            externalPerson = await externalPersonRepository.GetAsync(externalTransfer.ExternalPersonId);
                        }
                        else
                        {
                            supplier = await supplierCompanyRepository.GetAsync(externalTransfer.ExternalPersonId);
                        }

                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = externalTransfer.Id,
                            TransactionId = externalTransfer.ExternalTransferNo,
                            Date = externalTransfer.TransferDate,
                            DateString = Formater.FormatDateddMMyyyy(externalTransfer.TransferDate),
                            Status = Formater.GetEnumValueDescription<TransferStatus>(externalTransfer.Status),
                            Type = (byte)PersonalLedgerDataType.ExternalTransfer
                        };
                        if (externalTransfer.Received > 0)
                        {
                            personalLedgerViewModel.Received = (decimal)externalTransfer.Received;
                            personalLedgerViewModel.Description = "Received form "
                                + (externalPerson == null ? supplier.CompanyName : externalPerson.ExternalPersonName)
                                + $" as external transfer ({externalTransfer.Note})";
                        }
                        else
                        {
                            personalLedgerViewModel.Paid = (decimal)externalTransfer.Paid;
                            personalLedgerViewModel.Description = "Paid to "
                                + (externalPerson == null ? supplier.CompanyName : externalPerson.ExternalPersonName)
                                + $" as external transfer ({externalTransfer.Note})";
                        }
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }
                    foreach (DiningBillCollection diningBillCollection in diningData.DiningBillCollectionList)
                    {
                        string boarderName = diningData.DiningBoarderList.Find(x => x.Id == diningBillCollection.BoarderId).BoarderName;
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = diningBillCollection.Id,
                            TransactionId = diningBillCollection.DiningBillCollectionNo,
                            Date = diningBillCollection.CollectionDate,
                            DateString = Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate),
                            Received = diningBillCollection.Amount,
                            Description = "Received form " + boarderName + $" as dining bill ({diningBillCollection.Note})",
                            Status = Formater.GetEnumValueDescription<TransferStatus>(diningBillCollection.Status),
                            Type = (byte)PersonalLedgerDataType.DiningBillCollection
                        };
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }

                    foreach (DonationCollection donationCollection in donationData.DonationCollectionList)
                    {
                        string donorName = donationData.DonorList.Find(x => x.Id == donationCollection.DonorId).Name;
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = donationCollection.Id,
                            TransactionId = donationCollection.DonationCollectionNo,
                            Date = donationCollection.CollectionDate,
                            DateString = Formater.FormatDateddMMyyyy(donationCollection.CollectionDate),
                            Received = donationCollection.Amount,
                            Description = "Received form " + donorName + $" as donation collection ({donationCollection.Note})",
                            Status = Formater.GetEnumValueDescription<TransferStatus>(donationCollection.Status),
                            Type = (byte)PersonalLedgerDataType.DonationCollection
                        };
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }

                    foreach (FeeCollection feeCollection in educationData.FeeCollectionList)
                    {
                        string studentName = educationData.StudentList.Find(x => x.Id == feeCollection.StudentId).StudentName;
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = feeCollection.Id,
                            TransactionId = feeCollection.FeeCollectionNo,
                            Date = feeCollection.CollectedDate,
                            DateString = Formater.FormatDateddMMyyyy(feeCollection.CollectedDate),
                            Received = feeCollection.Amount,
                            Description = $"Received from {studentName} as fee/s ({feeCollection.Note})",
                            Status = Formater.GetEnumValueDescription<FeeCollectionStatus>(feeCollection.Status),
                            Type = (byte)PersonalLedgerDataType.FeeCollection
                        };
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }
                    foreach (ExpenseVoucher expenseVoucher in expenseVouchers)
                    {
                        DateTime dateTime = (DateTime)expenseVoucher.ExpenseDate;
                        PersonalLedgerViewModel personalLedgerViewModel = new PersonalLedgerViewModel
                        {
                            Id = expenseVoucher.Id,
                            TransactionId = expenseVoucher.ExpenseVoucherNo,
                            Date = dateTime,
                            DateString = Formater.FormatDateddMMyyyy(dateTime),
                            Paid = (decimal)expenseVoucher.Amount,
                            Description = "Paid as "
                            + Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId) + " for "
                            + expenseVoucher.VoucherName + $"({expenseVoucher.Note})",
                            Status = Formater.GetEnumValueDescription<ExpenseVoucherStatus>(expenseVoucher.Status),
                            Type = (byte)PersonalLedgerDataType.ExpenseVoucher
                        };
                        personalLedgerViewModels.Add(personalLedgerViewModel);
                    }
                    var returnableData = personalLedgerViewModels.Where(x => x.Date.Date.AddDays(1) > searchKeyFromDate
                    && x.Date.Date <= searchKey.toDate).ToList();
                    var previousData = personalLedgerViewModels.Where(x => x.Date.Date < searchKeyFromDate)
                        .OrderBy(x => x.Date).ToList();
                    if (previousData.Count > 0)
                    {
                        decimal previousPaidTotal = previousData.Sum(x => x.Paid);
                        decimal previousReceivedTotal = previousData.Sum(x => x.Received);
                        PersonalLedgerViewModel previousRecord = new PersonalLedgerViewModel();
                        previousRecord.Description = "B/F";
                        previousRecord.TransactionId = "N/A";
                        previousRecord.DateString = Formater.FormatDateddMMyyyy(searchKeyFromDate.AddDays(-1));
                        previousRecord.HasPreviousRecord = true;
                        previousRecord.Date = previousData.LastOrDefault().Date.AddDays(-1);
                        if (previousPaidTotal > previousReceivedTotal)
                        {
                            previousRecord.Paid = previousPaidTotal - previousReceivedTotal;
                            previousRecord.Balance = 0;
                        }
                        else
                        {
                            previousRecord.Received = previousReceivedTotal - previousPaidTotal;
                            previousRecord.Balance = previousReceivedTotal - previousPaidTotal;
                        }
                        returnableData.Add(previousRecord);
                    }
                    List<PersonalLedgerViewModel> result = new List<PersonalLedgerViewModel>();
                    returnableData = returnableData.OrderBy(x => x.Date).ToList();
                    if (returnableData.Count > 0)
                    {
                        foreach (var item in RunningTotal(returnableData))
                        {
                            result.Add(item);
                        }
                    }
                    PersonalLedgerViewModel totalRecord = new PersonalLedgerViewModel()
                    {
                        Description = "Total",
                        Balance = result.Sum(x => x.Received) - result.Sum(x => x.Paid),
                        Received = result.Sum(x => x.Received),
                        Paid = result.Sum(x => x.Paid)
                    };
                    result.Add(totalRecord);
                    response.Message = returnableData.Count() + " ledger data retrived successfully";
                    response.ResponseObj = new { reportData = result, personName = personName };
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Sorry! Your are not a user...";
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Get Personal Ledger! Please try again...";
            }
            return response;
        }
        public IEnumerable<PersonalLedgerViewModel> RunningTotal(List<PersonalLedgerViewModel>
            personalLedgerViewModels)
        {
            decimal runningTotal = 0;
            foreach (var personalLedgerViewModel in personalLedgerViewModels)
            {
                runningTotal = runningTotal + Convert.ToDecimal((personalLedgerViewModel.Received
                    - personalLedgerViewModel.Paid));
                personalLedgerViewModel.Balance = runningTotal;
                yield return personalLedgerViewModel;
            }
        }
    }
}
