using Common.Models;

namespace Common.EntityModels
{
    public class InventoryPurchase : BaseModel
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
        public byte Status { get; set; }
    }
}
