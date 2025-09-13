using Common.Models;

namespace Common.EntityModels
{
    public class WarehouseAdjustment : BaseModel
    {
        public string WarehouseAdjustmentNo { get; set; }
        public long WarehouseId { get; set; }
        public bool IsIn { get; set; }
        public DateTime AdjustmentDate { get; set; }
        public string Note { get; set; }
        public bool IsApproved { get; set; }
        public bool IsLocked { get; set; }
        public byte Status { get; set; }
    }
}