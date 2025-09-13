using Common.Models;

namespace Common.EntityModels
{
    public partial class DonationDistributionDetails : PrimaryKeyModel
    {
        public long DonationDistributionId { get; set; }
        public long AllocationId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
    }
}
