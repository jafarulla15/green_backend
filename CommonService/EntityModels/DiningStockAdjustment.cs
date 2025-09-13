using Common.Models;

namespace Common.EntityModels
{
    public partial class DiningStockAdjustment : BaseModel
    {
        public string DiningStockAdjustmentNo { get; set; }
        public DateTime AdjustmentForMonth { get; set; }
        public byte Status { get; set; }
    }
}
