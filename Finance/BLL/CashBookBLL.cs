using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace Finance.BLL
{
    public class CashBookBLL
    {
        private readonly IRepository<BankTransfer> bankTransferRepository;
        private readonly IRepository<MobileBankingTransfer> mobileBankingTransferRepository;
        private readonly IRepository<InternalTransfer> internalTransferRepository;
        private readonly IRepository<ExternalTransfer> externalTransferRepository;
        private readonly IRepository<BankAccount> bankAccountRepository;
        private readonly IRepository<FixedExpense> fixedExpenseRepository;
        private readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
        private readonly IRepository<ExpenseHead> expenseHeadRepository;
        private readonly IRepository<SupplierCompany> supplierCompanyRepository;
        private readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
        private readonly IRepository<ExternalPerson> externalPersonRepository;
        private readonly IRepository<ServiceProviders> serviceProviderRepository;

        public CashBookBLL(IRepository<BankTransfer> bankTransferRepository,
            IRepository<MobileBankingTransfer> mobileBankingTransferRepository, IRepository<InternalTransfer> internalTransferRepository,
            IRepository<ExternalTransfer> externalTransferRepository, IRepository<BankAccount> bankAccountRepository,
            IRepository<FixedExpense> fixedExpenseRepository, IRepository<MobileBankingAccount> mobileBankingAccountRepository,
            IRepository<ExpenseHead> expenseHeadRepository, IRepository<SupplierCompany> supplierCompanyRepository,
            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<ExternalPerson> externalPersonRepository,
            IRepository<ServiceProviders> serviceProviderRepository)
        {
            this.bankTransferRepository = bankTransferRepository;
            this.mobileBankingTransferRepository = mobileBankingTransferRepository;
            this.internalTransferRepository = internalTransferRepository;
            this.externalTransferRepository = externalTransferRepository;
            this.bankAccountRepository = bankAccountRepository;
            this.fixedExpenseRepository = fixedExpenseRepository;
            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
            this.expenseHeadRepository = expenseHeadRepository;
            this.supplierCompanyRepository = supplierCompanyRepository;
            this.expenseVoucherRepository = expenseVoucherRepository;
            this.externalPersonRepository = externalPersonRepository;
            this.serviceProviderRepository = serviceProviderRepository;
        }
        public async Task<ResponseMessage> GetCashBook(RequestMessage request, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var searchKey = JsonConvert.DeserializeObject<SearchInDateRangeViewModel>(request.Content);
                DateTime toDate = searchKey.ToDate != null ? ((DateTime)searchKey.ToDate).Date : searchKey.FromDate.Date;
                DateTime fromDate = searchKey.FromDate.Date;

                List<CashBookViewModel> cashBookViewModels = new List<CashBookViewModel>();

                //Dining
                ReportingDataFromDiningViewModel diningData = await ApiHelper.ApiPostAsync<ReportingDataFromDiningViewModel>(request.Content, "DiningCommonOperation/cashBookData", accessToken);

                //Donation
                ReportingDataFromDonationViewModel donationData = await ApiHelper.ApiPostAsync<ReportingDataFromDonationViewModel>(request.Content, "DonationCommonOperation/cashBookData", accessToken);

                //Human-Resource
                ReportingDataFromHumanResourceViewModel humanResourceData = await ApiHelper.ApiPostAsync<ReportingDataFromHumanResourceViewModel>(request.Content, "HumanResourceCommonOperation/cashBookData", accessToken);

                //Education
                ReportingDataFromEducationViewModel educationData = await ApiHelper.ApiPostAsync<ReportingDataFromEducationViewModel>(request.Content, "EducationCommonOperation/cashBookData", accessToken);

                //ServiceHelper
                List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);

                List<BankTransfer> bankTransfers = await bankTransferRepository.FilterListAsync(x =>
               x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransectionDate.Date <= toDate
               && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                List<MobileBankingTransfer> mobileBankingTransfers = await mobileBankingTransferRepository.FilterListAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransectionDate.Date <= toDate
                && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                List<InternalTransfer> internalTransfers = await internalTransferRepository.FilterListAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransferDate.Date <= toDate
                && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                List<ExternalTransfer> externalTransfers = await externalTransferRepository.FilterListAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && x.TransferDate.Date <=
                toDate && (x.Status == (byte)TransferStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                List<FixedExpense> fixedExpenses = await fixedExpenseRepository.FilterListAsync(x => x.InstituteId
               == token.InstituteID && x.CampusId == token.CampusID && x.FixedExpenseDate.Date <= toDate
               && (x.Status == (byte)FeeCollectionStatus.Approved || x.Status == (byte)TransferStatus.Requested));

                List<ExpenseVoucher> expenseVouchers = await expenseVoucherRepository.FilterListAsync
                    (x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID && (x.Status == (byte)ExpenseVoucherStatus.Approved
                    || x.Status == (byte)ExpenseVoucherStatus.Submitted || x.Status == (byte)ExpenseVoucherStatus.Audited));
                expenseVouchers = expenseVouchers.FindAll(x => x.ObjActionHistory.SubmittedDate != null
                    && ((DateTime)x.ObjActionHistory.SubmittedDate).Date <= toDate);
                foreach (BankTransfer bankTransfer in bankTransfers)
                {
                    string userName = users.Find(x => x.Id == bankTransfer.ObjActionHistory.CreatedBy).FullName;
                    BankAccount bankAccount = await bankAccountRepository.GetAsync(bankTransfer.BankAccountId);
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = bankTransfer.BankTransferNo,
                        Date = bankTransfer.TransectionDate,
                        DateString = Formater.FormatDateddMMyyyy(bankTransfer.TransectionDate),
                        EmployeeName = userName
                    };
                    if (bankTransfer.Withdraw > 0)
                    {
                        cashBookViewModel.Received = (decimal)bankTransfer.Withdraw;
                        cashBookViewModel.Description = "It is withdrawn form "
                            + bankAccount.AccountName + " - " + bankAccount.AccountNo
                            + " - " + bankAccount.BankName + ", " + bankAccount.BranchName + " as bank transfer by " + userName;
                    }
                    else
                    {
                        cashBookViewModel.Paid = (decimal)bankTransfer.Deposit;
                        cashBookViewModel.Description = userName + " deposited to "
                            + bankAccount.AccountName + " - " + bankAccount.AccountNo
                            + " - " + bankAccount.BankName + ", " + bankAccount.BranchName + " as bank transfer";
                    }
                    cashBookViewModels.Add(cashBookViewModel);
                }
                foreach (MobileBankingTransfer mobileBankingTransfer in mobileBankingTransfers)
                {
                    string personName = users.Find(x => x.Id == mobileBankingTransfer.ObjActionHistory.CreatedBy).FullName;
                    MobileBankingAccount mobileBankingAccount = await mobileBankingAccountRepository.GetAsync(mobileBankingTransfer.MobileBankingAccId);
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = mobileBankingTransfer.MobileBankingTransferNo,
                        Date = mobileBankingTransfer.TransectionDate,
                        DateString = Formater.FormatDateddMMyyyy(mobileBankingTransfer.TransectionDate),
                        EmployeeName = personName
                    };
                    if (mobileBankingTransfer.Withdraw > 0)
                    {
                        cashBookViewModel.Received = (decimal)mobileBankingTransfer.Withdraw;
                        cashBookViewModel.Description = "It is withdrawn form "
                            + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                            + mobileBankingAccount.MobileBankingMobileNo + " as Mobile bank transfer" + personName;
                    }
                    else
                    {
                        cashBookViewModel.Paid = (decimal)mobileBankingTransfer.Deposit;
                        cashBookViewModel.Description = personName + " deposited to "
                            + Formater.GetEnumValueDescription<MobileBankingAccType>(mobileBankingAccount.MobileBankingAccType) + " - "
                            + Formater.GetEnumValueDescription<MobileBankingType>(mobileBankingAccount.MobileBankingType) + ", "
                            + mobileBankingAccount.MobileBankingMobileNo + " as Mobile bank transfer";
                    }
                    cashBookViewModels.Add(cashBookViewModel);
                }
                foreach (ExternalTransfer externalTransfer in externalTransfers)
                {
                    string sentByName = users.Find(x => x.Id == externalTransfer.ObjActionHistory.CreatedBy).FullName;

                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = externalTransfer.ExternalTransferNo,
                        Date = externalTransfer.TransferDate,
                        DateString = Formater.FormatDateddMMyyyy(externalTransfer.TransferDate),
                        EmployeeName = sentByName
                    };
                    if (externalTransfer.Received > 0)
                    {
                        cashBookViewModel.Received = (decimal)externalTransfer.Received;
                        cashBookViewModel.Description = sentByName + " receive form "
                            + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                              externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                              supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName);
                    }
                    else
                    {
                        cashBookViewModel.Paid = (decimal)externalTransfer.Paid;
                        cashBookViewModel.Description = sentByName + " paid to "
                            + (externalTransfer.ExternalTypeId == (byte)ExternalType.ExternalPerson ?
                              externalPersonRepository.Get(externalTransfer.ExternalPersonId).ExternalPersonName :
                              supplierCompanyRepository.Get(externalTransfer.ExternalPersonId).CompanyName);
                    }
                    cashBookViewModels.Add(cashBookViewModel);
                }
                foreach (DiningBillCollection diningBillCollection in diningData.DiningBillCollectionList)
                {
                    string userName = users.Find(x => x.Id == diningBillCollection.ObjActionHistory.CreatedBy).FullName;
                    string boarderName = diningData.DiningBoarderList.Find(x => x.Id == diningBillCollection.BoarderId).BoarderName;
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = diningBillCollection.DiningBillCollectionNo,
                        Date = diningBillCollection.CollectionDate,
                        DateString = Formater.FormatDateddMMyyyy(diningBillCollection.CollectionDate),
                        Received = diningBillCollection.Amount,
                        EmployeeName = boarderName,
                        Description = userName + " recieved form " + boarderName + " as dining bill"
                    };
                    cashBookViewModels.Add(cashBookViewModel);
                }
                List<Donor> donors = await ApiHelper.ApiPostAsync<List<Donor>>("0", "Donor/search", accessToken);
                foreach (DonationCollection donationCollection in donationData.DonationCollectionList)
                {
                    string donorName = donors.Find(x => x.Id == donationCollection.DonorId).Name;
                    string userName = users.Find(x => x.Id == donationCollection.ObjActionHistory.CreatedBy).FullName;
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = donationCollection.DonationCollectionNo,
                        Date = donationCollection.CollectionDate,
                        DateString = Formater.FormatDateddMMyyyy(donationCollection.CollectionDate),
                        Received = donationCollection.Amount,
                        EmployeeName = userName,
                        Description = userName + " recieved form " + donorName + " as donation collection"
                    };
                    cashBookViewModels.Add(cashBookViewModel);
                }
                foreach (DonationDistribution donationDistribution in educationData.SwDonationDistributionList)
                {
                    string candidateName = educationData.SwDonationCandidateList.Find(x => x.Id == donationDistribution.CandidateId).CandidateName;
                    string userName = users.Find(x => x.Id == donationDistribution.ObjActionHistory.CreatedBy).FullName;
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = donationDistribution.DonationDistributionNo,
                        Date = donationDistribution.DistributionDate,
                        DateString = Formater.FormatDateddMMyyyy(donationDistribution.DistributionDate),
                        Paid = donationDistribution.Amount,
                        EmployeeName = userName,
                        Description = userName + " paid to " + candidateName + " as student welfare donation distribution"
                    };
                    cashBookViewModels.Add(cashBookViewModel);
                }
                foreach (EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment in humanResourceData.EmployeeSalaryAllowancePaymentList)
                {
                    string employeeName = humanResourceData.EmployeeList.Find(x => x.Id == employeeSalaryAllowancePayment.EmployeeId).EmployeeName;
                    string userName = users.Find(x => x.Id == employeeSalaryAllowancePayment.ObjActionHistory.CreatedBy).FullName;
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = employeeSalaryAllowancePayment.EmployeeSalaryAllowancePaymentNo,
                        Date = employeeSalaryAllowancePayment.PaymentDate,
                        DateString = Formater.FormatDateddMMyyyy(employeeSalaryAllowancePayment.PaymentDate),
                        Paid = employeeSalaryAllowancePayment.Amount,
                        EmployeeName = userName,
                        Description = userName + " paid tk to " + employeeName + " as allowance"
                    };
                    cashBookViewModels.Add(cashBookViewModel);
                }
                foreach (FeeCollection feeCollection in educationData.FeeCollectionList)
                {
                    string studentName = educationData.StudentList.Find(x => x.Id == feeCollection.StudentId).StudentName;
                    string userName = users.Find(x => x.Id == feeCollection.ObjActionHistory.CreatedBy).FullName;
                    List<FeeCollectionDetails> collectionDetails = educationData.FeeCollectionDetailsList.FindAll(x => x.FeeCollectionId == feeCollection.Id);
                    foreach (FeeCollectionDetails item in collectionDetails)
                    {
                        string feeName = educationData.FeesList.Find(x => x.Id == item.FeeId).FeeName;
                        CashBookViewModel cashBookViewModel = new CashBookViewModel
                        {
                            TransactionId = feeCollection.FeeCollectionNo,
                            Date = feeCollection.CollectedDate,
                            DateString = Formater.FormatDateddMMyyyy(feeCollection.CollectedDate),
                            Received = feeCollection.Amount,
                            EmployeeName = userName,
                            Description = userName + " recieved form " + studentName + " as " + feeName
                        };
                        cashBookViewModels.Add(cashBookViewModel);
                    }
                }

                foreach (FixedExpense fixedExpense in fixedExpenses)
                {
                    string serviceProviderName = serviceProviderRepository.Get(fixedExpense.ServiceProviderId).ServiceProviderName;
                    ExpenseHead expenseHead = await expenseHeadRepository.GetAsync(fixedExpense.ExpenseHeadId);
                    while (expenseHead.ParentId > 0)
                    {
                        ExpenseHead paresntHead = await expenseHeadRepository.GetAsync(expenseHead.ParentId);
                        expenseHead.Name = paresntHead.Name + ">" + expenseHead.Name;
                        expenseHead.ParentId = paresntHead.ParentId;
                    }
                    string userName = users.Find(x => x.Id == fixedExpense.ObjActionHistory.CreatedBy).FullName;
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = fixedExpense.FixedExpenseNo,
                        Date = fixedExpense.FixedExpenseDate,
                        DateString = Formater.FormatDateddMMyyyy(fixedExpense.FixedExpenseDate),
                        Paid = fixedExpense.Amount,
                        EmployeeName = userName,
                        Description = userName + " paid as " + expenseHead.Name + " to " + serviceProviderName
                    };
                    cashBookViewModels.Add(cashBookViewModel);
                }
                foreach (ExpenseVoucher expenseVoucher in expenseVouchers)
                {
                    string userName = users.Find(x => x.Id == expenseVoucher.ObjActionHistory.CreatedBy).FullName;
                    CashBookViewModel cashBookViewModel = new CashBookViewModel
                    {
                        TransactionId = expenseVoucher.ExpenseVoucherNo,
                        Date = (DateTime)expenseVoucher.ObjActionHistory.SubmittedDate,
                        DateString = Formater.FormatDateddMMyyyy(expenseVoucher.ObjActionHistory.SubmittedDate),
                        Paid = (decimal)expenseVoucher.Amount,
                        EmployeeName = userName,
                        Description = userName + " paid as "
                        + Formater.GetEnumValueDescription<ExpenseType>(expenseVoucher.ExpenseTypeId) + " for "
                        + expenseVoucher.VoucherName
                    };
                    cashBookViewModels.Add(cashBookViewModel);
                }
                var returnableData = cashBookViewModels.Where(x => x.Date.Date >= fromDate.Date
                    && x.Date.Date <= toDate.Date).ToList();
                var previousData = cashBookViewModels.Where(x => x.Date.Date < fromDate.Date)
                    .OrderBy(x => x.Date).ToList();
                if (previousData.Count > 0)
                {
                    decimal previousPaidTotal = previousData.Sum(x => x.Paid);
                    decimal previousReceivedTotal = previousData.Sum(x => x.Received);
                    CashBookViewModel previousRecord = new CashBookViewModel();
                    previousRecord.Description = "B/F";
                    previousRecord.TransactionId = "N/A";
                    previousRecord.DateString = Formater.FormatDateddMMyyyy(fromDate);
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
                List<CashBookViewModel> result = new List<CashBookViewModel>();
                returnableData = returnableData.OrderBy(x => x.Date).ToList();
                if (returnableData.Count > 0)
                {
                    foreach (var item in RunningTotal(returnableData))
                    {
                        result.Add(item);
                    }
                }
                CashBookViewModel totalRecord = new CashBookViewModel()
                {
                    Description = "Total",
                    Balance = result.Sum(x => x.Received) - result.Sum(x => x.Paid),
                    Received = result.Sum(x => x.Received),
                    Paid = result.Sum(x => x.Paid)
                };
                result.Add(totalRecord);
                response.Message = "Cash book data retrived successfully";
                response.ResponseObj = result;
            }
            catch (Exception e)
            {
                response.Message = "Failed To Get Cash Book! Please try again...";
            }
            return response;
        }
        public IEnumerable<CashBookViewModel> RunningTotal(List<CashBookViewModel> cashBookViewModels)
        {
            decimal runningTotal = 0;
            foreach (var cashBookViewModel in cashBookViewModels)
            {
                runningTotal = runningTotal + Convert.ToDecimal((cashBookViewModel.Received - cashBookViewModel.Paid));
                cashBookViewModel.Balance = runningTotal;
                yield return cashBookViewModel;
            }
        }
    }
}
