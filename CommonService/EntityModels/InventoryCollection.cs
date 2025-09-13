using Common.Models;

namespace Common.EntityModels
{
    public class InventoryCollection : BaseModel
    {
        public string InventoryCollectionNo { get; set; }
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public DateTime CollectionDate { get; set; }
        public byte CollectionModeId { get; set; }
        public string Instrument { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
