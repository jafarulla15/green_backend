using Common.Models;

namespace Common.EntityModels
{
    public partial class FixedExpense : BaseModel, IVoucherBaseClass
    {
        public string FixedExpenseNo { get; set; }
        public long ServiceProviderId { get; set; }
        public long ExpenseHeadId { get; set; }
        public long? VoucherId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public long ResponsibleId { get; set; }
        public DateTime FixedExpenseDate { get; set; }
        public byte Status { get; set; }
    }
}
