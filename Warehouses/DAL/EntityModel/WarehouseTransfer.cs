using Common.Models;

namespace Common.EntityModels
{
    public class WarehouseTransfer : BaseModel
    {
        public string WarehouseTransferNo { get; set; }
        public long WarehouseIdFrom { get; set; }
        public long WarehouseIdTo { get; set; }
        public DateTime TransferDate { get; set; }
        public string Note { get; set; }
        public bool IsApproved { get; set; }
        public bool? IsLocked { get; set; }
        public byte Status { get; set; }
    }
}
