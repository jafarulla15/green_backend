using Common.Models;

using System;

namespace Common.EntityModels
{
    public class WarehouseManagement : BaseModel
    {
        public long WarehouseId { get; set; }
        public long? SalesId { get; set; }
        public long? SalesItemId { get; set; }
        public long? PurchaseId { get; set; }
        public long? PurchaseItemId { get; set; }
        public decimal Qty { get; set; }
    }
}
