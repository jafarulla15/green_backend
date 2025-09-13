using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class DiningExpense : BaseModel, IVoucherBaseClass
    {
        public string DiningExpenseNo { get; set; }
        public DateTime ExpenseDate { get; set; }
        public long ExpenseHeadId { get; set; }
        public bool IsStockProduct { get; set; }
        public string ProductName { get; set; }
        public decimal Rate { get; set; }
        [Column(TypeName = "decimal(16,3)")]
        public decimal Qty { get; set; }
        public decimal Amount { get; set; }
        public string Unit { get; set; }
        public string Note { get; set; }
        public long ResponsibleId { get; set; }
        public byte Status { get; set; }
        public long? VoucherId { get; set; }
    }
}
