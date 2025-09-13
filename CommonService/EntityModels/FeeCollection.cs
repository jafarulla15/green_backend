using Common.Models;

namespace Common.EntityModels
{
    public partial class FeeCollection : BaseModel
    {
        public string FeeCollectionNo { get; set; }
        //public long? StudentId { get; set; }
        //public long? ApplicantId { get; set; }
        public string FeeCollectionNoUser { get; set; }
        public long StudentId { get; set; }
        public long ClassSettingId { get; set; }
        public byte? CollectionModeId { get; set; }
        //public byte FeeTypeId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public string Instrument { get; set; }
        public long CollectedBy { get; set; }
        public DateTime CollectedDate { get; set; }
        public byte Status { get; set; }
    }
}
