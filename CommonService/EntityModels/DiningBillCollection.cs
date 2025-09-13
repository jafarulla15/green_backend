using Common.Models;

namespace Common.EntityModels
{
    public partial class DiningBillCollection : BaseModel
    {
        public string DiningBillCollectionNo { get; set; }
        public long BoarderId { get; set; }
        public byte PaymentModeId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public string Instrument { get; set; }
        public string CollectionNo { get; set; }
        public DateTime CollectionDate { get; set; }
        public byte Status { get; set; }
    }
}
