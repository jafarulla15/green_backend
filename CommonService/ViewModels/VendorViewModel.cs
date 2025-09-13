namespace Common.ViewModels
{
    public class VendorViewModel : BaseViewModel
    {
        public string VendorNo { get; set; }
        public string Name { get; set; }
        public long GuarantorId { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string RegistrationNo { get; set; }
        public string Tin { get; set; }
        public decimal? CreditLimit { get; set; }
        public decimal? DiscountPercent { get; set; }
        public DateTime? DayOfPayment { get; set; }
        public string Picture { get; set; }
        public string File { get; set; }
        public DateTime? LastTranscectionDate { get; set; }
    }
    public class VedorDetailsViewModel : VendorViewModel
    {
        public string DayOfPaymentString { get; set; }
        public string GurantorName { get; set; }
        public string StatusName { get; set; }
    }
}

