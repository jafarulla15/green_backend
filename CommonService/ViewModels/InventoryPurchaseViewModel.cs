using Common.EntityModels;

namespace Common.ViewModels
{
    public class InventoryPurchaseViewModel : BaseViewModel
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
        public decimal? PaidAmount { get; set; }
        public string StatusName { get; set; }
        public List<PurchaseItem> PurchasedItems { get; set; }
        public List<PurchaseItemViewModel> PurchasedItemDetails { get; set; }
    }
    public class InventoryPurchaseDetailsViewModel : InventoryPurchaseViewModel
    {
        public string DateString { get; set; }
        public string SupplierName { get; set; }
        public string PurchaseModeName { get; set; }
        public string WarehouseName { get; set; }
    }
    public class PurchaseAddDataViewModel
    {
        public List<Warehouse> Warehouses { get; set; }
        public List<Supplier> Suppliers { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
    }
}
