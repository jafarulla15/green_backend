using Common.Models;

namespace Common.EntityModels
{
    public partial class DecisionMaking : BaseModel
    {
        public string DecisionMakingNo { get; set; }
        public string Decision { get; set; }
        public long CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public byte Status { get; set; }
    }
}
