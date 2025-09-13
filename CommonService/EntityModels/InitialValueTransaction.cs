using Common.Models;

namespace Common.EntityModels
{
    public class InitialValueTransaction : BaseModel
    {
        public string InitialValueTransactionNo { get; set; }
        public string TransactionNoUser { get; set; }
        public byte InitialValueType { get; set; }
        public DateTime TransactionDate { get; set; }
        public long PersonId { get; set; }
        public string PersonType { get; set; }
        public long? ClassSettingId { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RecieveAmount { get; set; }
        public byte CollectionModeId { get; set; }
        public string Instrument { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
