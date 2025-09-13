using Common.Models;

namespace Common.EntityModels
{
    public partial class DonationPayable : BaseModel
    {
        public string DonationPayableNo { get; set; }
        public long DonorId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public long DonationSettingId { get; set; }
        public byte DonationTypeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ApplicableFor { get; set; }
        public DateTime AppliedDate { get; set; }
        public byte Status { get; set; }
    }
}
