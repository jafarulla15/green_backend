using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class DonationSetting : BaseModel
    {
        public string DonationSettingNo { get; set; }
        public long DonorId { get; set; }
        public long DonationHeadId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal DonationAmount { get; set; }
        public byte DonationTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DonationPayable DonationPayable { get; set; }
        [NotMapped]
        public DonationCollectionDetails DonationCollectionDetails { get; set; }
    }
}
