using Common.Models;

namespace Common.EntityModels
{
    public class InventoryPayment : BaseModel
    {
        public string InventoryPaymentNo { get; set; }
        public long SupplierId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public byte PaymentModeId { get; set; }
        public string Instrument { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
