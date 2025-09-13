using Common.Models;

namespace Common.EntityModels
{
    public partial class SwAllocationPayable : BaseModel
    {
        public string SwAllocationPayableNo { get; set; }
        public long CandidateId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public long AllocationId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ApplicableDate { get; set; }
        public DateTime AppliedDate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CaptureDate { get; set; }
        public byte Status { get; set; }
    }
}
