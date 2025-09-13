using Common.Models;

namespace Common.EntityModels
{
    public partial class GeneralExpense : BaseModel, IVoucherBaseClass
    {
        public string GeneralExpenseNo { get; set; }
        public DateTime ExpenseDate { get; set; }
        public long ExpenseHeadId { get; set; }
        public bool IsStockItem { get; set; }
        public string ItemName { get; set; }
        public decimal Rate { get; set; }
        public decimal Qty { get; set; }
        public decimal Amount { get; set; }
        public string Unit { get; set; }
        public long? VoucherId { get; set; }
        public string Note { get; set; }
        public long ResponsibleId { get; set; }
        public byte Status { get; set; }
    }
}
