using Common.Models;

namespace Common.EntityModels
{
    public class MessagePurchase : BaseModel
    {
        public string MessagePurchaseNo { get; set; }
        public int PurchasedMessage { get; set; }
        public decimal Rate { get; set; }
        public byte Status { get; set; }
    }
}
