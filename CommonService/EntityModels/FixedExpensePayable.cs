using Common.Models;

namespace Common.EntityModels
{
    public partial class FixedExpensePayable : BaseModel
    {
        public string FixedExpensePayableNo { get; set; }
        public long ExpenseHeadId { get; set; }
        public long PayableTypeId { get; set; }
        public long FixedExpenseSettingId { get; set; }
        public long ServiceProviderId { get; set; }
        public decimal ExpenseAmount { get; set; }
        public DateTime ApplicableFor { get; set; }
        public DateTime AppliedDate { get; set; }
        public byte Status { get; set; }
    }
}
