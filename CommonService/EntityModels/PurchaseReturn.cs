using Common.Models;

namespace Common.EntityModels
{
    public class PurchaseReturn : BaseModel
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
        public byte Status { get; set; }
    }
}
