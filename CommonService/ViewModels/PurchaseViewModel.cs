namespace Common.ViewModels
{
    public class PurchaseViewModel : BaseViewModel
    {
        public string InventoryPurchaseNo { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int ItemQty { get; set; }
        public decimal ItemTotal { get; set; }
        public decimal? VATAmount { get; set; }

        public decimal? TransportCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OthersCost { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal? DiscountAmount { get; set; }

        public decimal TotalAmount { get; set; }
        public byte PurchaseModeId { get; set; }
        public long? SupplierId { get; set; }
        public long? WarehouseId { get; set; }
        public string Note { get; set; }
        public string Instrument { get; set; }
    }
    public class PurchaseTableDataViewModel : PurchaseViewModel
    {
        public string PurchaseDateString { get; set; }
        public string SupplierName { get; set; }
        public string StatusName { get; set; }
        public string WarehouseName { get; set; }
        public string PurchaseModeName { get; set; }
        public List<PurchaseDetailsTableDataViewModel> purchaseDetailsTableDataViewModels { get; set; }
    }
}
