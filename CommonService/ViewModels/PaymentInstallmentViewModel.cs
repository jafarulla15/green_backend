namespace Common.ViewModels
{
    public class PaymentInstallmentViewModel : BaseViewModel
    {
        public string PaymentInstallmentNo { get; set; }
        public byte ClientTypeId { get; set; }
        public long ClientId { get; set; }
        public string ClientName { get; set; }
        public string PayableId { get; set; }
        public decimal TotalPayble { get; set; }
        public string Installment { get; set; }
    }
    public class InstallmentDetailsViewModel : PaymentInstallmentViewModel
    {
        public string ClientTypeName { get; set; }
        public string PayableName { get; set; }
        public string StatusName { get; set; }
        public int InstallmentQty { get; set; }
        public decimal Downpayment { get; set; }
        public List<InstallmentModel> AllInstallment { get; set; }
    }
    public class InstallmentModel
    {
        public string Name { get; set; }
        public DateTime PaymentDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal Amount { get; set; }
    }
}
