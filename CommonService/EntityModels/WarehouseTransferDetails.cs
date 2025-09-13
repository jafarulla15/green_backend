using Common.Models;

using System;

namespace Common.EntityModels
{
    public class WarehouseTransferDetails : BaseModel
    {
        public long WareHouseTransferId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
    }
}
