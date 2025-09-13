using Common.Models;

namespace Common.EntityModels
{
    public class PurchaseItem : PrimaryKeyModel
    {
        public long PurchaseId { get; set; }
        public long ProductId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? AdditionalCost { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
