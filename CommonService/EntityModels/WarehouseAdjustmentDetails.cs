using Common.Models;

using System;

namespace Common.EntityModels
{
    public class WarehouseAdjustmentDetails : BaseModel
    {
        public long WareHouseAdjustmentId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
    }
}
