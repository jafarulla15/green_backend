namespace Common.ViewModels
{
    public class DiningExpenseViewModel : BaseViewModel
    {
        public string ExpenseNo { get; set; }
        public DateTime ExpenseDate { get; set; }
        public long ExpenseHeadId { get; set; }
        public bool IsStockProduct { get; set; }
        public string ProductName { get; set; }
        public decimal Rate { get; set; }
        public decimal Qty { get; set; }
        public long? VoucherId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public string Unit { get; set; }
        public bool IsChecked { get; set; }
        public bool IsLocked { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsSaved { get; set; }
        public string ActionName { get; set; }
    }
    public class DiningExpenseDetailsViewModel : DiningExpenseViewModel
    {
        public string VoucherNo { get; set; }
        public string IsStockProductStatus { get; set; }
        public string StatusName { get; set; }
        public string ExpenseDateString { get; set; }
        public string ExpenseHeadName { get; set; }
        public string VoucherIdString { get; set; }
        public string CreatedByName { get; set; }
        public string ItemName { get; set; }
        public string Responsible { get; set; }
    }
}
