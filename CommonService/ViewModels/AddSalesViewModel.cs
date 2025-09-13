namespace Common.ViewModels
{
    public class AddSalesViewModel : BaseViewModel
    {
        //Sales
        public string SalesNo { get; set; }
        public DateTime Date { get; set; }
        public int ItemQty { get; set; }
        public decimal ItemTotal { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal? TransportCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OthersCost { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal TotalBill { get; set; }
        public byte SalesModeId { get; set; }
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        public long? WarehouseId { get; set; }
        public string Note { get; set; }

        //SalesItem
        public List<SalesItemViewModel> SalesItems { get; set; }

        //WarehouseManagement
        public long? PurchaseId { get; set; }
        public long? PurchaseItemId { get; set; }
        public decimal? Qty { get; set; }

        // collection
        public decimal? ReceivedAmount { get; set; }
        public string Instrument { get; set; }
        public byte? CollectionModeId { get; set; }
    }
}
