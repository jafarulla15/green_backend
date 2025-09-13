using Common.EntityModels;

namespace Common.ViewModels
{
    public class PurchaseReturnViewModel : BaseViewModel
    {
        public string PurchaseReturnNo { get; set; }
        public DateTime ReturnDate { get; set; }
        public long PurchaseId { get; set; }
        public int ItemQty { get; set; }
        public decimal ItemTotal { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal? TransportCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OthersCost { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public byte PurchaseReturnModeId { get; set; }
        public long? SupplierId { get; set; }
        public long? WarehouseId { get; set; }
        public string Note { get; set; }
        public List<PurchaseReturnItemViewModel> PurchasedReturnItems { get; set; }
        public string StatusName { get; set; }
        public string Instrument { get; set; }
        public byte? CollectionModeId { get; set; }
    }
    public class PurchaseReturnDetailsViewModel : PurchaseReturnViewModel
    {
        public string ReturnDateString { get; set; }
        public string SupplierName { get; set; }
        public string WarehouseName { get; set; }
        public string PurchaseReturnModeName { get; set; }
    }
    public class PurchaseReturnAddDataViewModel
    {
        public long SupplierId { get; set; }
        public long WarehouseId { get; set; }
        public string SupplierName { get; set; }
        public List<Warehouse> Warehouses { get; set; }
        public List<PurchaseReturnItemViewModel> PurchasedReturnItems { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
    }
}
