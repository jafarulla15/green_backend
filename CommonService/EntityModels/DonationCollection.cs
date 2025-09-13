using Common.Models;

namespace Common.EntityModels
{
    public partial class DonationCollection : BaseModel
    {
        public string DonationCollectionNo { get; set; }
        public string DonationCollectionNoUser { get; set; }
        public long DonorId { get; set; }
        public byte CollectionModeId { get; set; }
        public byte DonationTypeId { get; set; }
        public string Instrument { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public DateTime CollectionDate { get; set; }
        public long ResponsibleId { get; set; }
        public byte Status { get; set; }
    }
}
