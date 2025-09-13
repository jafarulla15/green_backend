using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace Finance.BLL
{
    public class JournalBLL
    {
        private readonly IRepository<InitialValue> initialValueRepository;
        private readonly IRepository<BankTransfer> bankTransferRepository;
        private readonly IRepository<MobileBankingTransfer> mobileBankingTransferRepository;
        private readonly IRepository<InternalTransfer> internalTransferRepository;
        private readonly IRepository<ExternalTransfer> externalTransferRepository;
        private readonly IRepository<FixedExpense> fixedExpenseRepository;
        private readonly IRepository<FixedExpensePayable> fixedExpensePayableRepository;
        private readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
        private readonly IRepository<InitialValueDetails> initialValueDetailsRepository;
        private readonly IRepository<BankAccount> bankAccountRepository;
        private readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
        private readonly IRepository<ExternalPerson> externalPersonRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<SupplierCompany> supplierCompanyRepository;
        private readonly IRepository<ServiceProviders> serviceProviderRepository;

        public JournalBLL(IRepository<InitialValue> initialValueRepository, IRepository<BankTransfer> bankTransferRepository,
            IRepository<MobileBankingTransfer> mobileBankingTransferRepository, IRepository<InternalTransfer> internalTransferRepository,
            IRepository<ExternalTransfer> externalTransferRepository, IRepository<FixedExpense> fixedExpenseRepository,
            IRepository<FixedExpensePayable> fixedExpensePayableRepository, IRepository<MobileBankingAccount> mobileBankingAccountRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<InitialValueDetails> initialValueDetailsRepository,
            IRepository<BankAccount> bankAccountRepository, IRepository<ExternalPerson> externalPersonRepository,
            IRepository<ExpenseHead> expenseHeadRepository, IRepository<SupplierCompany> supplierCompanyRepository,
            IRepository<ServiceProviders> serviceProviderRepository)
        {
            this.initialValueRepository = initialValueRepository;
            this.bankTransferRepository = bankTransferRepository;
            this.mobileBankingTransferRepository = mobileBankingTransferRepository;
            this.internalTransferRepository = internalTransferRepository;
            this.externalTransferRepository = externalTransferRepository;
            this.fixedExpenseRepository = fixedExpenseRepository;
            this.fixedExpensePayableRepository = fixedExpensePayableRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
            this.initialValueDetailsRepository = initialValueDetailsRepository;
            this.bankAccountRepository = bankAccountRepository;
            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
            this.externalPersonRepository = externalPersonRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.supplierCompanyRepository = supplierCompanyRepository;
            this.serviceProviderRepository = serviceProviderRepository;
        }
        public async Task<ResponseMessage> GetJournal(RequestMessage request, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var searchKey = JsonConvert.DeserializeObject<SearchInDateRangeViewModel>(request.Content);
                DateTime searchKeyToDate = searchKey.ToDate != null ? ((DateTime)searchKey.ToDate).Date : searchKey.FromDate.Date;
                DateTime searchKeyFromDate = searchKey.FromDate.Date;

                List<JournalViewModel> journalViewModels = new List<JournalViewModel>();
                //ServiceHelper
                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                //Education
                ReportingDataFromEducationViewModel educationData = await ApiHelper.ApiPostAsync<ReportingDataFromEducationViewModel>(request.Content, "EducationCommonOperation/jurnalData", accessToken);

                //Dining
                ReportingDataFromDiningViewModel diningData = await ApiHelper.ApiPostAsync<ReportingDataFromDiningViewModel>(request.Content, "DiningCommonOperation/jurnalData", accessToken);

                //Donation
                ReportingDataFromDonationViewModel donationData = await ApiHelper.ApiPostAsync<ReportingDataFromDonationViewModel>(request.Content, "DonationCommonOperation/jurnalData", accessToken);

                //Human
                ReportingDataFromHumanResourceViewModel humanResourceData = await ApiHelper.ApiPostAsync<ReportingDataFromHumanResourceViewModel>(request.Content, "HumanResourceCommonOperation/jurnalData", accessToken);


                List<InitialValue> initialValues = await initialValueRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.Date.Date >=
                    searchKeyFromDate && x.Date.Date <= searchKeyToDate && x.Status == (byte)Status.Active);

                List<BankTransfer> bankTransfers = await bankTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransectionDate.Date >= searchKeyFromDate &&
                    x.TransectionDate.Date <= searchKeyToDate && x.Status == (byte)TransferStatus.Approved);

                List<MobileBankingTransfer> mobileBankingTransfers = await mobileBankingTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransectionDate.Date >= searchKeyFromDate
                    && x.TransectionDate.Date <= searchKeyToDate && x.Status == (byte)TransferStatus.Approved);

                List<InternalTransfer> internalTransfers = await internalTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransferDate >= searchKeyFromDate
                    && x.TransferDate <= searchKeyToDate && x.Status == (byte)TransferStatus.Approved);

                List<ExternalTransfer> externalTransfers = await externalTransferRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransferDate >= searchKeyFromDate
                    && x.TransferDate <= searchKeyToDate && x.Status == (byte)TransferStatus.Approved);

                List<FixedExpense> fixedExpenses = await fixedExpenseRepository.FilterListAsync(x => x.InstituteId == token.InstituteID
                    && x.CampusId == token.CampusID && x.FixedExpenseDate.Date >= searchKeyFromDate
                    && x.FixedExpenseDate.Date <= searchKeyToDate && x.Status == (byte)ExpenseVoucherStatus.Approved);

                List<FixedExpensePayable> fixedExpensePayables = await fixedExpensePayableRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.AppliedDate.Date >= searchKeyFromDate
                    && x.AppliedDate.Date <= searchKeyToDate && x.Status == (byte)Status.Active);

                List<ExpenseVoucher> expenseVouchers = await expenseVoucherRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.ExpenseDate != null
                    && ((DateTime)x.ExpenseDate).Date >= searchKeyFromDate && ((DateTime)x.ExpenseDate).Date <= searchKeyToDate
                    && x.Status == (byte)ExpenseVoucherStatus.Approved);

                foreach (InitialValue initialValue in initialValues)
                {
                    List<InitialValueDetails> valueDetails = await initialValueDetailsRepository.FilterListAsync(x => x.InitialValueId == initialValue.Id);
                    JournalViewModel journalViewModel1 = new JournalViewModel
                    {
                        JournalNo = initialValue.InitialValueNo,
                        Date = initialValue.Date,
                        DateString = Formater.FormatDateddMMyyyy(initialValue.Date),
                        Received = (decimal)valueDetails.Sum(x => x.RecieveAmount),
                        Description = "It is an initial value of " + Formater.GetEnumValueDescription<InitialValueType>(initialValue.InitialValueType)
                    };
                    journalViewModels.Add(journalViewModel1);
                    foreach (InitialValueDetails item in valueDetails)
                    {
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = initialValue.InitialValueNo,
                            Date = initialValue.Date,
                            DateString = Formater.FormatDateddMMyyyy(initialValue.Date)
                        };
                        if (item.RecieveAmount > 0)
                            journalViewModel.Paid = (decimal)item.RecieveAmount;
                        else
                            journalViewModel.Received = (decimal)item.PaidAmount;
                        string name = "";
                        switch (initialValue.InitialValueType)
                        {
                            case (byte)InitialValueType.BankTransfer:
                                {
                                    BankAccount bankAccount = await bankAccountRepository.GetAsync(item.PersonId);
                                    name = bankAccount.AccountName + " - " + bankAccount.AccountNo + " - " + bankAccount.BankName + ", " + bankAccount.BranchName;
                                }
                                break;
                            case (byte)InitialValueType.DiningBill:
                                {
                                    name = diningData.DiningBoarderList.Find(x => x.Id == item.PersonId).BoarderName;
                                }
                                break;
                            case (byte)InitialValueType.Donation:
                                {
                                    name = donationData.DonorList.Find(x => x.Id == item.PersonId).Name;
                                }
                                break;
                            case (byte)InitialValueType.ExternalTransfer:
                                {
                                    name = externalPersonRepository.Get(item.PersonId).ExternalPersonName;
                                }
                                break;
                            case (byte)InitialValueType.Fee:
                                {
                                    name = educationData.StudentList.Find(x => x.Id == item.PersonId).StudentName;
                                }
                                break;
                            case (byte)InitialValueType.InternalTransfer:
                                {
                                    name = humanResourceData.EmployeeList.Find(x => x.Id == item.PersonId).EmployeeName;
                                }
                                break;
                            case (byte)InitialValueType.MobileBankingTransfer:
                                {
                                    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(item.PersonId);
                                    name = Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                                            + mobileBankingAccount.MobileBankingMobileNo;
                                }
                                break;
                            default:
                                break;
                        }
                        journalViewModel.Description = name + " has this amount as initial value ";
                        journalViewModels.Add(journalViewModel);
                    }
                }
                foreach (BankTransfer bankTransfer in bankTransfers)
                {
                    BankAccount bankAccount = await bankAccountRepository.GetAsync(bankTransfer.BankAccountId);
                    string userName = users.Find(x => x.Id == bankTransfer.ObjActionHistory.CreatedBy).FullName;
                    JournalViewModel journalViewModel = new JournalViewModel
                    {
                        JournalNo = bankTransfer.BankTransferNo,
                        Date = bankTransfer.TransectionDate,
                        DateString = Formater.FormatDateddMMyyyy(bankTransfer.TransectionDate)
                    };
                    if (bankTransfer.Withdraw > 0)
                    {
                        journalViewModel.Paid = (decimal)bankTransfer.Withdraw;
                        journalViewModel.Description = "It is withdrawn form "
                            + bankAccount.AccountName + " - " + bankAccount.AccountNo
                            + " - " + bankAccount.BankName + ", " + bankAccount.BranchName
                            + " as bank transfer by " + userName;
                    }
                    else
                    {
                        journalViewModel.Paid = (decimal)bankTransfer.Deposit;
                        journalViewModel.Description = userName + " deposited to "
                            + bankAccount.AccountName + " - " + bankAccount.AccountNo
                            + " - " + bankAccount.BankName + ", " + bankAccount.BranchName + " as bank transfer";
                    }
                    journalViewModels.Add(journalViewModel);
                    JournalViewModel journalViewModel2 = new JournalViewModel
                    {
                        JournalNo = bankTransfer.BankTransferNo,
                        Date = bankTransfer.TransectionDate,
                        DateString = Formater.FormatDateddMMyyyy(bankTransfer.TransectionDate)
                    };
                    if (bankTransfer.Withdraw > 0)
                    {
                        journalViewModel2.Received = (decimal)bankTransfer.Withdraw;
                        journalViewModel2.Description = userName + " withdrew form "
                            + bankAccount.AccountName + " - " + bankAccount.AccountNo
                            + " - " + bankAccount.BankName + ", " + bankAccount.BranchName + " as bank transfer";
                    }
                    else
                    {
                        journalViewModel2.Received = (decimal)bankTransfer.Deposit;
                        journalViewModel2.Description = " It is deposited to "
                            + bankAccount.AccountName + " - " + bankAccount.AccountNo
                            + " - " + bankAccount.BankName + ", " + bankAccount.BranchName + " as bank transfer by " + userName;
                    }
                    journalViewModels.Add(journalViewModel2);
                }
                foreach (MobileBankingTransfer mobileBankingTransfer in mobileBankingTransfers)
                {
                    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(mobileBankingTransfer.MobileBankingAccId);
                    string userName = users.Find(x => x.Id == mobileBankingTransfer.ObjActionHistory.CreatedBy).FullName;
                    JournalViewModel journalViewModel = new JournalViewModel
                    {
                        JournalNo = mobileBankingTransfer.MobileBankingTransferNo,
                        Date = mobileBankingTransfer.TransectionDate,
                        DateString = Formater.FormatDateddMMyyyy(mobileBankingTransfer.TransectionDate)
                    };
                    if (mobileBankingTransfer.Withdraw > 0)
                    {
                        journalViewModel.Paid = (decimal)mobileBankingTransfer.Withdraw;
                        journalViewModel.Description = "It is withdrawn form "
                            + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                            + mobileBankingAccount.MobileBankingMobileNo + " as Mobile bank transfer" + userName;
                    }
                    else
                    {
                        journalViewModel.Paid = (decimal)mobileBankingTransfer.Deposit;
                        journalViewModel.Description = userName + " deposited to "
                            + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                            + mobileBankingAccount.MobileBankingMobileNo + " as Mobile bank transfer";
                    }
                    journalViewModels.Add(journalViewModel);
                    JournalViewModel journalViewModel2 = new JournalViewModel
                    {
                        JournalNo = mobileBankingTransfer.MobileBankingTransferNo,
                        Date = mobileBankingTransfer.TransectionDate,
                        DateString = Formater.FormatDateddMMyyyy(mobileBankingTransfer.TransectionDate)
                    };
                    if (mobileBankingTransfer.Withdraw > 0)
                    {
                        journalViewModel2.Received = (decimal)mobileBankingTransfer.Withdraw;
                        journalViewModel2.Description = userName + " withdrew form "
                            + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                            + mobileBankingAccount.MobileBankingMobileNo + " as Mobile bank transfer";
                    }
                    else
                    {
                        journalViewModel2.Received = (decimal)mobileBankingTransfer.Deposit;
                        journalViewModel2.Description = " It is deposited to "
                            + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                            + mobileBankingAccount.MobileBankingMobileNo + " as Mobile bank transfer by " + userName;
                    }
                    journalViewModels.Add(journalViewModel2);
                }
                foreach (InternalTransfer internalTransfer in internalTransfers)
                {
                    string sentByName = users.Find(x => x.Id == internalTransfer.SentBy).FullName;
                    string sentToName = users.Find(x => x.Id == internalTransfer.SentTo).FullName;
                    JournalViewModel journalViewModel = new JournalViewModel
                    {
                        JournalNo = internalTransfer.InternalTransferNo,
                        Date = internalTransfer.TransferDate,
                        DateString = Formater.FormatDateddMMyyyy(internalTransfer.TransferDate),
                        Paid = internalTransfer.Amount,
                        Description = sentByName + " sent " + internalTransfer.Amount + " tk to " + sentToName
                    };
                    journalViewModels.Add(journalViewModel);
                    JournalViewModel journalViewModel2 = new JournalViewModel
                    {
                        JournalNo = internalTransfer.InternalTransferNo,
                        Date = internalTransfer.TransferDate,
                        DateString = Formater.FormatDateddMMyyyy(internalTransfer.TransferDate),
                        Received = internalTransfer.Amount,
                        Description = sentToName + " recieved " + internalTransfer.Amount + " form " + sentByName
                    };
                    journalViewModels.Add(journalViewModel2);
                }
                foreach (ExternalTransfer externalTransfer in externalTransfers)
                {
                    string sentByName = users.Find(x => x.Id == externalTransfer.ObjActionHistory.CreatedBy).FullName;
                    JournalViewModel journalViewModel = new JournalViewModel
                    {
                        JournalNo = externalTransfer.ExternalTransferNo,
                        Date = externalTransfer.TransferDate,
                        DateString = Formater.FormatDateddMMyyyy(externalTransfer.TransferDate),
                    };
                    if (externalTransfer.Received > 0)
                    {
                        journalViewModel.Received = (decimal)externalTransfer.Received;
                        journalViewModel.Description = sentByName + " received form "
                            + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                              externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                              supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName);
                    }
                    else
                    {
                        journalViewModel.Paid = (decimal)externalTransfer.Paid;
                        journalViewModel.Description = sentByName + " paid to "
                            + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                              externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                              supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName);
                    }
                    journalViewModels.Add(journalViewModel);
                }
                if (diningData != null)
                {
                    foreach (DiningBill diningBill in diningData.DiningBillList)
                    {
                        List<DiningBillDetails> billDetails = diningData.DiningBillDetailsList.FindAll(x => x.DiningBillId == diningBill.Id);
                        foreach (var details in billDetails)
                        {
                            string boarderName = diningData.DiningBoarderList.Find(x => x.Id == details.BoarderId).BoarderName;
                            JournalViewModel journalViewModel = new JournalViewModel
                            {
                                JournalNo = diningBill.DiningBillNo,
                                Date = diningBill.BillMonth,
                                DateString = Formater.FormatDateddMMyyyy(diningBill.BillMonth),
                                Receivable = details.TotalBill,
                                Description = boarderName + " will pay as dining bill"
                            };
                            journalViewModels.Add(journalViewModel);
                        }
                    }
                    foreach (DiningBillCollection diningBillCollection in diningData.DiningBillCollectionList)
                    {
                        string boarderName = diningData.DiningBoarderList.Find(x => x.Id == diningBillCollection.BoarderId).BoarderName;
                        string userName = users.Find(x => x.Id == diningBillCollection.ObjActionHistory.CreatedBy).FullName;
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = diningBillCollection.DiningBillCollectionNo,
                            Date = diningBillCollection.CollectionDate,
                            DateString = Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate),
                            Received = diningBillCollection.Amount,
                            Description = userName + " recieved form " + boarderName + " as dining bill"
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                }
                if (donationData != null)
                {
                    foreach (DonationPayable donationPayable in donationData.DonationPayableList)
                    {
                        string donorName = donationData.DonorList.Find(x => x.Id == donationPayable.DonorId).Name;
                        DonationSetting donationSetting = donationData.DonationSettingList.Find(x => x.Id == donationPayable.DonationSettingId);
                        DonationHead donationHead = donationData.DonationHeadList.Find(x => x.Id == donationSetting.DonationHeadId);
                        while (donationHead.DonationParentId > 0)
                        {
                            DonationHead paresntHead = donationData.DonationHeadList.FindAll(x => x.Id == donationHead.DonationParentId).FirstOrDefault();
                            donationHead.DonationHeadName = paresntHead.DonationHeadName + ">" + donationHead.DonationHeadName;
                            donationHead.DonationParentId = paresntHead.DonationParentId;
                        }
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = donationSetting.DonationSettingNo,
                            Date = donationPayable.AppliedDate,
                            DateString = Formater.FormatDateddMMyyyy(donationPayable.AppliedDate),
                            Receivable = donationPayable.Amount,
                            Description = donorName + " will pay as donation payable of " + donationHead.DonationHeadName
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                    foreach (DonationCollection donationCollection in donationData.DonationCollectionList)
                    {
                        string donorName = donationData.DonorList.Find(x => x.Id == donationCollection.DonorId).Name;
                        string userName = users.Find(x => x.Id == donationCollection.ObjActionHistory.CreatedBy).FullName;
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = donationCollection.DonationCollectionNo,
                            Date = donationCollection.CollectionDate,
                            DateString = Formater.FormatDateddMMyyyy(donationCollection.CollectionDate),
                            Received = donationCollection.Amount,
                            Description = userName + " recieved form " + donorName + " as donation collection"
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                }
                if (humanResourceData != null)
                {
                    foreach (EmployeeProvidentFund employeeProvidentFund in humanResourceData.EmployeeProvidentFundList)
                    {
                        string employeeName = humanResourceData.EmployeeList.Find(x => x.Id == employeeProvidentFund.EmployeeId).EmployeeName;
                        EmployeeProvidentFundSetting employeeProvidentFundSetting = humanResourceData.EmployeeProvidentFundSettingList.Find(x => x.Id == employeeProvidentFund.ProvidentFundSettingId);
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = employeeProvidentFundSetting.EmployeeProvidentFundSettingNo,
                            Date = employeeProvidentFund.ApplicableDate,
                            DateString = Formater.FormatDateddMMyyyy(employeeProvidentFund.ApplicableDate),
                            Payable = employeeProvidentFund.InstituteAmount + employeeProvidentFund.EmployeeAmount,
                            Description = employeeName + " will get as provident fund of "
                            + humanResourceData.EmployeeProvidentFundNameList.Find(x => x.Id == employeeProvidentFundSetting.ProvidentFundNameId).ProvidentFundName
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                    foreach (EmployeeSalaryPayable employeeSalaryPayable in humanResourceData.EmployeeSalaryPayableList)
                    {
                        string employeeName = humanResourceData.EmployeeList.Find(x => x.Id == employeeSalaryPayable.EmployeeId).EmployeeName;
                        string employeeSalarySettingNo = humanResourceData.EmployeeSalarySettingList.Find(x => x.Id == employeeSalaryPayable.SalarySettingId).EmployeeSalarySettingNo;
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = employeeSalarySettingNo,
                            Date = employeeSalaryPayable.AppliedDate,
                            DateString = Formater.FormatDateddMMyyyy(employeeSalaryPayable.AppliedDate),
                            Payable = employeeSalaryPayable.PayableAmount,
                            Description = employeeName + " will get as salary"
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                    foreach (EmployeeAllowancePayable employeeAllowancePayable in humanResourceData.EmployeeAllowancePayableList)
                    {
                        string employeeName = humanResourceData.EmployeeList.Find(x => x.Id == employeeAllowancePayable.EmployeeId).EmployeeName;
                        EmployeeAllowanceSetting employeeAllowanceSetting = humanResourceData.EmployeeAllowanceSettingList.Find(x => x.Id == employeeAllowancePayable.AllowanceSettingId);
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = employeeAllowancePayable.EmployeeAllowancePayableNo,
                            Date = employeeAllowancePayable.AppliedDate,
                            DateString = Formater.FormatDateddMMyyyy(employeeAllowancePayable.AppliedDate),
                            Payable = employeeAllowancePayable.Amount,
                            Description = employeeName + " will get as "
                            + humanResourceData.EmployeeAllowanceNameList.Find(x => x.Id == employeeAllowanceSetting.AllowanceNameId).Name
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                    foreach (EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment in humanResourceData.EmployeeSalaryAllowancePaymentList)
                    {
                        string employeeName = humanResourceData.EmployeeList.Find(x => x.Id == employeeSalaryAllowancePayment.EmployeeId).EmployeeName;
                        string responsible = users.Find(x => x.Id == employeeSalaryAllowancePayment.ObjActionHistory.CreatedBy).FullName;

                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = employeeSalaryAllowancePayment.EmployeeSalaryAllowancePaymentNo,
                            Date = employeeSalaryAllowancePayment.PaymentDate,
                            DateString = Formater.FormatDateddMMyyyy(employeeSalaryAllowancePayment.PaymentDate),
                            Paid = employeeSalaryAllowancePayment.Amount,
                            Description = responsible + " paid tk to " + employeeName + " as allowance"
                        };
                        journalViewModels.Add(journalViewModel);

                        JournalViewModel journalViewModel2 = new JournalViewModel
                        {
                            JournalNo = employeeSalaryAllowancePayment.EmployeeSalaryAllowancePaymentNo,
                            Date = employeeSalaryAllowancePayment.PaymentDate,
                            DateString = Formater.FormatDateddMMyyyy(employeeSalaryAllowancePayment.PaymentDate),
                            Received = employeeSalaryAllowancePayment.Amount,
                            Description = employeeName + " recieved " + employeeSalaryAllowancePayment.Amount + " form "
                            + responsible + " as allowance"
                        };
                        journalViewModels.Add(journalViewModel2);
                    }
                }
                if (educationData != null)
                {
                    foreach (FeePayable feepayable in educationData.FeePayableList)
                    {
                        string studentName = educationData.StudentList.Find(x => x.Id == feepayable.StudentId).StudentName;
                        FeeSetting feesetting = educationData.FeeSettingList.Find(x => x.Id == feepayable.FeeSettingId);
                        string feeName = educationData.FeesList.Find(x => x.Id == feesetting.FeeId).FeeName;
                        JournalViewModel journalviewmodel = new JournalViewModel
                        {
                            JournalNo = feepayable.FeePayableNo,
                            Date = feepayable.AppliedDate,
                            DateString = Formater.FormatDateddMMyyyy(feepayable.AppliedDate),
                            Payable = feepayable.FeeAmount,
                            Description = studentName + " will pay " + feepayable.FeeAmount + " tk as " + feeName
                        };
                        journalViewModels.Add(journalviewmodel);
                    }
                    foreach (FeeCollection feeCollection in educationData.FeeCollectionList)
                    {
                        string studentName = educationData.StudentList.Find(x => x.Id == feeCollection.StudentId).StudentName;
                        string responsible = users.Find(x => x.Id == feeCollection.ObjActionHistory.CreatedBy).FullName;
                        List<FeeCollectionDetails> collectionDetails = educationData.FeeCollectionDetailsList.FindAll(x => x.FeeCollectionId == feeCollection.Id);
                        foreach (FeeCollectionDetails item in collectionDetails)
                        {
                            JournalViewModel journalViewModel = new JournalViewModel
                            {
                                JournalNo = feeCollection.FeeCollectionNo,
                                Date = feeCollection.CollectedDate,
                                DateString = Formater.FormatDateddMMyyyy(feeCollection.CollectedDate),
                                Received = feeCollection.Amount,
                                Description = responsible + " recieved form "
                                + studentName + " as " + educationData.FeesList.Find(x => x.Id == item.FeeId).FeeName
                            };
                            journalViewModels.Add(journalViewModel);
                        }
                    }
                    foreach (DonationCollection donationCollection in educationData.SwDonationCollectionList)
                    {
                        string donorName = educationData.SwDonorList.Find(x => x.Id == donationCollection.DonorId).Name;
                        string userName = users.Find(x => x.Id == donationCollection.ObjActionHistory.CreatedBy).FullName;
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = donationCollection.DonationCollectionNo,
                            Date = donationCollection.CollectionDate,
                            DateString = Formater.FormatDateddMMyyyy(donationCollection.CollectionDate),
                            Received = donationCollection.Amount,
                            Description = userName + " recieved form " + donorName + " as donation collection"
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                    foreach (SwAllocationPayable swDonationPayable in educationData.SwDonationPayableList)
                    {
                        string candidateName = educationData.SwDonationCandidateList.Find(x => x.Id == swDonationPayable.CandidateId).CandidateName;
                        string donationAllocationNo = educationData.SwDonationAllocationList.Find(x => x.Id == swDonationPayable.AllocationId).DonationAllocationNo;
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = donationAllocationNo,
                            Date = swDonationPayable.ApplicableDate,
                            DateString = Formater.FormatDateddMMyyyy(swDonationPayable.ApplicableDate),
                            Payable = swDonationPayable.Amount,
                            Description = candidateName + " will get as student welfare donation"
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                    foreach (DonationDistribution donationDistribution in educationData.SwDonationDistributionList)
                    {
                        string candidateName = educationData.SwDonationCandidateList.Find(x => x.Id == donationDistribution.CandidateId).CandidateName;
                        string userName = users.Find(x => x.Id == donationDistribution.ObjActionHistory.CreatedBy).FullName;
                        JournalViewModel journalViewModel = new JournalViewModel
                        {
                            JournalNo = donationDistribution.DonationDistributionNo,
                            Date = donationDistribution.DistributionDate,
                            DateString = Formater.FormatDateddMMyyyy(donationDistribution.DistributionDate),
                            Paid = donationDistribution.Amount,
                            Description = userName + " paid to " + candidateName + " as student welfare donation distribution"
                        };
                        journalViewModels.Add(journalViewModel);
                    }
                }
                foreach (FixedExpense fixedExpense in fixedExpenses)
                {
                    ExpenseHead expenseHead = await expenseHeadRepository.GetAsync(fixedExpense.ExpenseHeadId);
                    while (expenseHead.ParentId > 0)
                    {
                        ExpenseHead paresntHead = await expenseHeadRepository.GetAsync(expenseHead.ParentId);
                        expenseHead.Name = paresntHead.Name + ">" + expenseHead.Name;
                        expenseHead.ParentId = paresntHead.ParentId;
                    }
                    string responsible = users.Find(x => x.Id == fixedExpense.ObjActionHistory.CreatedBy).FullName;
                    JournalViewModel journalViewModel = new JournalViewModel
                    {
                        JournalNo = fixedExpense.FixedExpenseNo,
                        Date = fixedExpense.FixedExpenseDate,
                        DateString = Formater.FormatDateddMMyyyy(fixedExpense.FixedExpenseDate),
                        Paid = fixedExpense.Amount,
                        Description = responsible + " paid as " + expenseHead.Name + " to " + serviceProviderRepository.Get(fixedExpense.ServiceProviderId).ServiceProviderName
                };
                    journalViewModels.Add(journalViewModel);
                }
                foreach (FixedExpensePayable fixedExpensePayable in fixedExpensePayables)
                {
                    ExpenseHead expenseHead = await expenseHeadRepository.GetAsync(fixedExpensePayable.ExpenseHeadId);
                    while (expenseHead.ParentId > 0)
                    {
                        ExpenseHead paresntHead = await expenseHeadRepository.GetAsync(expenseHead.ParentId);
                        expenseHead.Name = paresntHead.Name + ">" + expenseHead.Name;
                        expenseHead.ParentId = paresntHead.ParentId;
                    }
                    JournalViewModel journalViewModel = new JournalViewModel
                    {
                        JournalNo = fixedExpensePayable.FixedExpensePayableNo,
                        Date = fixedExpensePayable.AppliedDate,
                        DateString = Formater.FormatDateddMMyyyy(fixedExpensePayable.AppliedDate),
                        Payable = fixedExpensePayable.ExpenseAmount,
                        Description = serviceProviderRepository.Get(fixedExpensePayable.ServiceProviderId).ServiceProviderName + " will get as " + expenseHead.Name
                    };
                    journalViewModels.Add(journalViewModel);
                }
                foreach (ExpenseVoucher expenseVoucher in expenseVouchers)
                {
                    string responsible = users.Find(x => x.Id == expenseVoucher.ObjActionHistory.CreatedBy).FullName;
                    JournalViewModel journalViewModel = new JournalViewModel
                    {
                        JournalNo = expenseVoucher.ExpenseVoucherNo,
                        Date = (DateTime)expenseVoucher.ExpenseDate,
                        DateString = Formater.FormatDateddMMyyyy(expenseVoucher.ExpenseDate),
                        Paid = (decimal)expenseVoucher.Amount,
                        Description = responsible + " paid as "
                        + Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId) + " for " +
                        expenseVoucher.VoucherName
                    };
                    journalViewModels.Add(journalViewModel);
                }

                journalViewModels = journalViewModels.OrderBy(x => x.Date).ToList();
                response.Message = "There are " + journalViewModels.Count() + " journals found!";
                response.ResponseObj = journalViewModels;
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Journal! Please try again...";
            }
            return response;
        }
    }
}
