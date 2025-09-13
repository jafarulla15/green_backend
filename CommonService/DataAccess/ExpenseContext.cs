//using Common.EntityModels;
//using Common.Repository;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace CommonBLL
//{
//    public class ExpenseContext
//    {
//        public readonly IRepository<InitialValue> initialValueRepository;
//        public readonly IRepository<BankTransfer> bankTransferRepository;
//        public readonly IRepository<MobileBankingTransfer> mobileBankingTransferRepository;
//        public readonly IRepository<InternalTransfer> internalTransferRepository;
//        public readonly IRepository<ExternalTransfer> externalTransferRepository;
//        public readonly IRepository<DiningBill> diningBillRepository;
//        public readonly IRepository<DiningBillCollection> diningBillCollectionRepository;
//        public readonly IRepository<DonationCollection> donationCollectionRepository;
//        public readonly IRepository<SwDonationPayable> swDonationPayableRepository;
//        public readonly IRepository<DonationDistribution> donationDistributionRepository;
//        public readonly IRepository<EmployeeProvidentFund> employeeProvidentFundRepository;
//        public readonly IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository;
//        public readonly IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository;
//        public readonly IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository;
//        public readonly IRepository<FeePayable> feePayableRepository;
//        public readonly IRepository<FeeCollection> feeCollectionRepository;
//        public readonly IRepository<FixedExpense> fixedExpenseRepository;
//        public readonly IRepository<FixedExpensePayable> fixedExpensePayableRepository;
//        public readonly IRepository<InitialValueDetails> initialValueDetailsRepository;
//        public readonly IRepository<Donor> donorRepository;
//        public readonly IRepository<Student> studentRepository;
//        public readonly IRepository<Employee> employeeRepository;
//        public readonly IRepository<BankAccount> bankAccountRepository;
//        public readonly IRepository<MobileBankingAccount> mobileBankingAccountRepository;
//        public readonly IRepository<DiningBoarder> diningBoarderRepository;
//        public readonly IRepository<ExternalPerson> externalPersonRepository;
//        public readonly IRepository<User> userRepository;
//        public readonly IRepository<DonationSetting> donationSettingRepository;
//        public readonly IRepository<DonationCandidate> donationCandidateRepository;
//        public readonly IRepository<DonationAllocation> donationAllocationRepository;
//        public readonly IRepository<EmployeeProvidentFundSetting> employeeProvidentFundSettingRepository;
//        public readonly IRepository<EmployeeSalarySetting> employeeSalarySettingRepository;
//        public readonly IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository;
//        public readonly IRepository<FeeSetting> feeSettingRepository;
//        public readonly IRepository<Fee> FeeRepository;
//        public readonly IRepository<FeeCollectionDetails> feeCollectionDetailsRepository;
//        public readonly IRepository<ServiceProvider> serviceProviderRepository;
//        public readonly IRepository<ExpenseHead> expenseHeadRepository;
//        public readonly IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository;
//        public readonly IRepository<DonationHead> donationHeadRepository;
//        public readonly IRepository<EmployeeProvidentFundName> employeeProvidentFundNameRepository;
//        public readonly IRepository<SupplierCompany> supplierCompanyRepository;
//        public readonly IRepository<ExpenseVoucher> expenseVoucherRepository;
//        public readonly IRepository<Student> applicantRepository;

//        public ExpenseContext(IRepository<InitialValue> initialValueRepository, IRepository<BankTransfer> bankTransferRepository,
//            IRepository<MobileBankingTransfer> mobileBankingTransferRepository, IRepository<DiningBill> diningBillRepository,
//            IRepository<InternalTransfer> internalTransferRepository, IRepository<ExternalTransfer> externalTransferRepository,
//            IRepository<DiningBillCollection> diningBillCollectionRepository, IRepository<DonationPayable> donationPayableRepository,
//            IRepository<DonationCollection> donationCollectionRepository, IRepository<SwDonationPayable> swDonationPayableRepository,
//            IRepository<DonationDistribution> donationDistributionRepository, IRepository<BankAccount> bankAccountRepository,
//            IRepository<EmployeeProvidentFund> employeeProvidentFundRepository, IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository,
//            IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository, IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository,
//            IRepository<FeePayable> feePayableRepository, IRepository<FeeCollection> feeCollectionRepository, IRepository<User> userRepository,
//            IRepository<FixedExpense> fixedExpenseRepository, IRepository<FixedExpensePayable> fixedExpensePayableRepository, IRepository<DonationSetting>
//            donationSettingRepository, IRepository<InitialValueDetails> initialValueDetailsRepository, IRepository<Donor> donorRepository,
//            IRepository<Student> studentRepository, IRepository<Employee> employeeRepository, IRepository<MobileBankingAccount> mobileBankingAccountRepository,
//            IRepository<DiningBoarder> diningBoarderRepository, IRepository<ExternalPerson> externalPersonRepository,
//            IRepository<DonationCandidate> donationCandidateRepository, IRepository<DonationAllocation> donationAllocationRepository,
//            IRepository<EmployeeProvidentFundSetting> employeeProvidentFundSettingRepository, IRepository<DonationHead> donationHeadRepository,
//            IRepository<EmployeeSalarySetting> employeeSalarySettingRepository, IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository,
//            IRepository<FeeSetting> feeSettingRepository,
//            IRepository<Fee> FeeRepository, IRepository<FeeCollectionDetails> feeCollectionDetailsRepository, IRepository<ServiceProvider> serviceProviderRepository,
//            IRepository<ExpenseHead> expenseHeadRepository, IRepository<EmployeeAllowanceName> employeeAllowanceNameRepository,
//            IRepository<EmployeeProvidentFundName> employeeProvidentFundNameRepository, IRepository<SupplierCompany> supplierCompanyRepository,
//            IRepository<ExpenseVoucher> expenseVoucherRepository, IRepository<Student> applicantRepository)
//        {
//            this.initialValueRepository = initialValueRepository;
//            this.bankTransferRepository = bankTransferRepository;
//            this.mobileBankingTransferRepository = mobileBankingTransferRepository;
//            this.internalTransferRepository = internalTransferRepository;
//            this.externalTransferRepository = externalTransferRepository;
//            this.diningBillRepository = diningBillRepository;
//            this.diningBillCollectionRepository = diningBillCollectionRepository;
//            this.donationCollectionRepository = donationCollectionRepository;
//            this.swDonationPayableRepository = swDonationPayableRepository;
//            this.donationDistributionRepository = donationDistributionRepository;
//            this.employeeProvidentFundRepository = employeeProvidentFundRepository;
//            this.employeeSalaryPayableRepository = employeeSalaryPayableRepository;
//            this.employeeAllowancePayableRepository = employeeAllowancePayableRepository;
//            this.employeeSalaryAllowancePaymentRepository = employeeSalaryAllowancePaymentRepository;
//            this.feePayableRepository = feePayableRepository;
//            this.feeCollectionRepository = feeCollectionRepository;
//            this.fixedExpenseRepository = fixedExpenseRepository;
//            this.fixedExpensePayableRepository = fixedExpensePayableRepository;
//            this.initialValueDetailsRepository = initialValueDetailsRepository;
//            this.donorRepository = donorRepository;
//            this.studentRepository = studentRepository;
//            this.employeeRepository = employeeRepository;
//            this.bankAccountRepository = bankAccountRepository;
//            this.mobileBankingAccountRepository = mobileBankingAccountRepository;
//            this.diningBoarderRepository = diningBoarderRepository;
//            this.externalPersonRepository = externalPersonRepository;
//            this.userRepository = userRepository;
//            this.donationSettingRepository = donationSettingRepository;
//            this.donationCandidateRepository = donationCandidateRepository;
//            this.donationAllocationRepository = donationAllocationRepository;
//            this.employeeProvidentFundSettingRepository = employeeProvidentFundSettingRepository;
//            this.employeeSalarySettingRepository = employeeSalarySettingRepository;
//            this.employeeAllowanceSettingRepository = employeeAllowanceSettingRepository;
//            this.feeSettingRepository = feeSettingRepository;
//            this.FeeRepository = FeeRepository;
//            this.feeCollectionDetailsRepository = feeCollectionDetailsRepository;
//            this.serviceProviderRepository = serviceProviderRepository;
//            this.expenseHeadRepository = expenseHeadRepository;
//            this.employeeAllowanceNameRepository = employeeAllowanceNameRepository;
//            this.donationHeadRepository = donationHeadRepository;
//            this.employeeProvidentFundNameRepository = employeeProvidentFundNameRepository;
//            this.supplierCompanyRepository = supplierCompanyRepository;
//            this.expenseVoucherRepository = expenseVoucherRepository;
//            this.applicantRepository = applicantRepository;
//        }
//    }
//}
