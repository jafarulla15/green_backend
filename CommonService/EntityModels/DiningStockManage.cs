using Common.Models;

namespace Common.EntityModels
{
    public partial class DiningStockManage : BaseModel
    {
        public string DiningStockManageNo { get; set; }
        public DateTime StockForMonth { get; set; }
        public long ProductId { get; set; }
        public decimal StockQty { get; set; }
        public decimal Rate { get; set; }
        public decimal Price { get; set; }
        public byte Status { get; set; }
    }
}
