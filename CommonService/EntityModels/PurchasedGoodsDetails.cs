using Common.Models;

namespace Common.EntityModels
{
    public partial class PurchasedGoodsDetails : PrimaryKeyModel
    {
        public long PurchasedGoodsId { get; set; }
        public long ProductId { get; set; }
        public decimal ProductRate { get; set; }
        public string Sku { get; set; }
        public string SerialNo { get; set; }
        public DateTime StabilityFromDate { get; set; }
        public DateTime StabilityToDate { get; set; }
        public byte Status { get; set; }
    }
}
