using Common.EntityModels;

namespace Common.ViewModels
{
    public class ReportingDataFromFinanceViewModel
    {
        public List<BankAccount> BankAccountList { get; set; }
        public List<MobileBankingAccount> MobileBankingAccountList { get; set; }
        public List<ExternalPerson> ExternalPersonList { get; set; }
        public List<SupplierCompany> SupplierCompanyList { get; set; }
        public List<BankTransfer> BankTransferList { get; set; }
        public List<MobileBankingTransfer> MobileBankingTransferList { get; set; }
        public List<InternalTransfer> InternalTransferList { get; set; }
        public List<ExternalTransfer> ExternalTransferList { get; set; }
        public List<FixedExpense> FixedExpenseList { get; set; }
        public List<FixedExpensePayable> FixedExpensePayableList { get; set; }
        public List<ExpenseVoucher> ExpenseVoucherList { get; set; }
        public List<ExpenseHead> ExpenseHeadList { get; set; }
    }
}
