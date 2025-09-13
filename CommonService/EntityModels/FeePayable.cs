using Common.Models;

namespace Common.EntityModels
{
    public partial class FeePayable : BaseModel
    {
        public long StudentId { get; set; }
        public string FeePayableNo { get; set; }
        public long FeeId { get; set; }
        public long FeeSettingId { get; set; }
        public int ApplicableTypeId { get; set; }
        public decimal FeeAmount { get; set; }
        public string Note { get; set; }
        public DateTime ApplicableFor { get; set; }
        public DateTime AppliedDate { get; set; }
        public byte Status { get; set; }
    }
}
