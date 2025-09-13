using Common.Models;

namespace Common.EntityModels
{
    public partial class DonationAllocationDetails : PrimaryKeyModel
    {
        public long DonationAllocationId { get; set; }
        public long CandidateId { get; set; }
    }
}
