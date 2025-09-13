using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class DonationAllocation : BaseModel
    {
        public string DonationAllocationNo { get; set; }
        public string AllocationNote { get; set; }
        public byte ApplicableTypeId { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime? ValidToDate { get; set; }
        public decimal Amount { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public SwAllocationPayable SwDonationPayable { get; set; }
        [NotMapped]
        public DonationDistributionDetails DonationDistributionDetails { get; set; }
    }
}
