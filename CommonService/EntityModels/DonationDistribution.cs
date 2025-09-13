using Common.Models;

namespace Common.EntityModels
{
    public partial class DonationDistribution : BaseModel, IVoucherBaseClass
    {
        public string DonationDistributionNo { get; set; }
        public long CandidateId { get; set; }
        public DateTime DistributionDate { get; set; }
        public decimal Amount { get; set; }
        public long ExpenseHeadId { get; set; }
        public long? VoucherId { get; set; }
        public string Note { get; set; }
        public long ResponsibleId { get; set; }
        public byte Status { get; set; }

        //reference to donation candidate
    }
}
