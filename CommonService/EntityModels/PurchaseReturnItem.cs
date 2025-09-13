using Common.Models;

namespace Common.EntityModels
{
    public class PurchaseReturnItem : PrimaryKeyModel
    {
        public long PurchaseReturnId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? AdditionalCost { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
