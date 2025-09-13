namespace Common.ViewModels
{
    public class CashBookViewModel
    {
        public string TransactionId { get; set; }
        public DateTime Date { get; set; }
        public string DateString { get; set; }
        public string Description { get; set; }
        public decimal Received { get; set; }
        public decimal Paid { get; set; }
        public decimal Balance { get; set; }
        public string EmployeeName { get; set; }
    }
}
