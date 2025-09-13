using System;

namespace Common.ViewModels
{
    public class WarehouseTransferViewModel : BaseViewModel
    {
        public string WarehouseTransferNo { get; set; }
        public long WarehouseIdFrom { get; set; }
        public long WarehouseIdTo { get; set; }
        public DateTime TransferDate { get; set; }
        public string Note { get; set; }
        public bool IsApproved { get; set; }
        public bool? IsLocked { get; set; }
    }
    public class WarehouseTransferDetailsViewModel : WarehouseTransferViewModel
    {
        public string StatusName { get; set; }
        public string WarehouseNameFrom { get; set; }
        public string WarehouseNameTo { get; set; }
        public string TransferDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
