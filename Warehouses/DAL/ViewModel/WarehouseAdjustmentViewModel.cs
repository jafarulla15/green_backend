using System;

namespace Common.ViewModels
{
    public class WarehouseAdjustmentViewModel : BaseViewModel
    {
        public string WarehouseAdjustmentNo { get; set; }
        public long WarehouseId { get; set; }
        public bool IsIn { get; set; }
        public DateTime AdjustmentDate { get; set; }
        public string Note { get; set; }
        public bool IsApproved { get; set; }
        public bool IsLocked { get; set; }
    }
    public class WarehouseAdjustmentDetailsViewModel: WarehouseAdjustmentViewModel
    {
        public string  InOut { get; set; }
        public string IsLockString { get; set; }
        public string IsApprovedStirng { get; set; }
        public string WarehouseName { get; set; }
        public string AdjustmentDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }

    }
}
