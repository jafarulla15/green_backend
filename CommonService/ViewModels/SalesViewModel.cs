namespace Common.ViewModels
{
    public class SalesViewModel : BaseViewModel
    {
        public string InventorySalesNo { get; set; }
        public DateTime SalesDate { get; set; }
        public int ItemQty { get; set; }
        public decimal ItemTotal { get; set; }
        public decimal? VATAmount { get; set; }
        //Below 3 items should transfer to a json or a table named AdditionalBill
        public decimal? TransportCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OthersCost { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal TotalBill { get; set; }
        public byte SalesModeId { get; set; }
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        //it should go to salesItem.
        public long? WarehouseId { get; set; }
        //public long? CounterId { get; set; }
        public string Note { get; set; }
        public List<SalesItemViewModel> SalesItems { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public string Instrument { get; set; }
        public byte? CollectionModeId { get; set; }
    }
    public class SalesDetailsViewModel : SalesViewModel
    {
        public string DateString { get; set; }
        public string CustomerName { get; set; }
        public string StatusName { get; set; }
        public string CustomerTypeName { get; set; }
        public string SalesModeName { get; set; }
        public string WarehouseName { get; set; }
    }
    public class ProcedToOrderViewModel
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public List<GCSalesOrderViewModel> OrderProduct { get; set; }
        public int TotalItem { get; set; }
        public byte DeliveryShedule { get; set; }
        public string DeliveryAddress { get; set; }
        public string DeliveryContactNo { get; set; }
        public byte PaymentMethod { get; set; }
    }
    public class GCSalesOrderViewModel
    {
        public long SalesItemId { get; set; }
        public int Qty { get; set; }
    }
    public class GCInvoiceDataViewModel
    {
        public long OrderId { get; set; }
        public string SalesOrderId { get; set; }
        public string OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethodName { get; set; }
        public decimal TotalItem { get; set; }
        public string OrderTime { get; set; }
        public string DeliveryTime { get; set; }
        public string DeliveryLocation { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public List<InventoryProductItemDetailsViewModel> ItemDetails { get; set; }
        public string StatusName { get; set; }
        public byte Status { get; set; }
    }
}
