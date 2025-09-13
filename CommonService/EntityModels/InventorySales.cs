using Common.Models;

namespace Common.EntityModels
{
    public class InventorySales : BaseModel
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
        public byte Status { get; set; }
        public string Instrument { get; set; }
    }
}
