using Common.Models;

using System;

namespace Common.EntityModels
{
    public class WarehouseProductItem : BaseModel
    {
        public long WarehouseId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
    }
}
