using Common.Models;

namespace Common.EntityModels
{
    public class FeeDeductionDetails : PrimaryKeyModel
    {
        public long FeeDeductionId { get; set; }
        public long FeeId { get; set; }
        public decimal FeeAmount { get; set; }
    }
}
