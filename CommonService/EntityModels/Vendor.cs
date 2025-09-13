using Common.Models;

namespace Common.EntityModels
{
    public class Vendor : BaseModel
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
        public byte Status { get; set; }
    }
}
