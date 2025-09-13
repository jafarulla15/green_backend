using Common.Models;

namespace Common.EntityModels
{
    public class HostelSeatAllocationAndVacant : BaseModel
    {
        public string HostelSeatAllocationAndVacantNo { get; set; }
        public bool IsAllowcation { get; set; }
        public long HostelId { get; set; }
        public DateTime AllocationAndVacantDate { get; set; }
        public string AllocationAndVacanDetails { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
