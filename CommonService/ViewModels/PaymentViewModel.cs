namespace Common.ViewModels
{
    public class PaymentViewModel : BaseViewModel
    {
        public string PaymentNo { get; set; }
        public long SupplierId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Note { get; set; }
        public byte PaymentModeId { get; set; }
        public string Instrument { get; set; }
    }
    public class PaymentDetailsViewModel : PaymentViewModel
    {
        public string SupplierName { get; set; }
        public string PaymentDateString { get; set; }
        public string PaymentMode { get; set; }
        public string StatusName { get; set; }
    }
    public class CreditorDetailsViewModel
    {
        public long Id { get; set; }
        public string CreditorNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public decimal? TotalPayble { get; set; }
        public decimal? PayAmount { get; set; }
    }
}
