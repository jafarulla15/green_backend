using Common.EntityModels;

namespace Common.ViewModels
{
    public class SalesReturnViewModel : BaseViewModel
    {
        public string SalesReturnNo { get; set; }
        public long SalesId { get; set; }
        public DateTime ReturnDate { get; set; }
        public int ItemQty { get; set; }
        public decimal ItemTotal { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal? TransportCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OthersCost { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal TotalBill { get; set; }
        public byte SalesReturnModeId { get; set; }
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        public long? WarehouseId { get; set; }
        public string Note { get; set; }

        public List<SalesReturnItemViewModel> SalesReturnItems { get; set; }
        public string StatusName { get; set; }
        public string Instrument { get; set; }
        public byte? CollectionModeId { get; set; }
    }
    public class SalesReturnDetailsViewModel : SalesReturnViewModel
    {
        public string ReturnDateString { get; set; }
        public string CustomerName { get; set; }
        public string CustomerTypeName { get; set; }
        public string SalesReturnModeName { get; set; }
        public string WarehouseName { get; set; }
    }
    public class SalesReturnAddDataViewModel
    {
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        public string CustomerTypeName { get; set; }
        public long WarehouseId { get; set; }
        public string CustomerName { get; set; }
        public List<Warehouse> Warehouses { get; set; }
        public List<SalesReturnItemViewModel> SalesReturnItems { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
    }
}
