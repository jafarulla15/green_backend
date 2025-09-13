using Common.Models;

namespace Common.EntityModels
{
    public partial class DonationCollectionDetails : PrimaryKeyModel
    {
        public long DonationCollectionId { get; set; }
        public long DonationSettingId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
        public byte Status { get; set; }
    }
}
