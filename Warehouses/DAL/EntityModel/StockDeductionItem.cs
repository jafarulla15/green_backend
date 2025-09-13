using Common.Models;

namespace Common.EntityModels
{
    public class StockDeductionItem : BaseModel
    {
        public long StockDeductionId { get; set; }
        public long ProductId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public long UnitId { get; set; }
    }
}
