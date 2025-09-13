using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class DonationHead : BaseModel
    {
        public string DonationHeadNo { get; set; }
        public long? DonationParentId { get; set; }
        public string DonationHeadName { get; set; }
        public byte? DonationTypeId { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DonationSetting DonationSetting { get; set; }
    }
}
