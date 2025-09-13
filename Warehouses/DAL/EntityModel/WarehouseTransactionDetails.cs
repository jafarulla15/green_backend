using Common.Models;

using System;

namespace Common.EntityModels
{
    public class WarehouseTransactionDetails : BaseModel
    {
        public long WarehouseTransactionId { get; set; }
        public long ReferenceType { get; set; }
        public long ReferenceParentId { get; set; }
        public long ReferenceId { get; set; }
        public long WarehouseId { get; set; }
        public long ProductId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Inqty { get; set; }
        public decimal OutQty { get; set; }
    }
}
