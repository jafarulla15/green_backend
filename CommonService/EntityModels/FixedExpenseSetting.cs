using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class FixedExpenseSetting : BaseModel
    {
        public string FixedExpenseSettingNo { get; set; }
        public byte PayableType { get; set; }
        public long ServiceProviderId { get; set; }
        public long ExpenseHeadId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public FixedExpensePayable FixedExpensePayable { get; set; }

    }
}
