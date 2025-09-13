using Common.Models;

namespace Common.EntityModels
{
    public class FeeDeduction : BaseModel
    {
        public string FeeDeductionNo { get; set; }
        public string FeeDeductionNoUser { get; set; }
        public long StudentId { get; set; }
        public long ClassSettingId { get; set; }
        //public byte? DeductionModeId { get; set; }
        //public byte FeeTypeId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public string Instrument { get; set; }
        public long DeductedBy { get; set; }
        public DateTime DeductedDate { get; set; }
        public byte Status { get; set; }
    }
}
