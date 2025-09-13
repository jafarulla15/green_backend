using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class Donor : BaseModel
    {
        public string DonorNo { get; set; }
        public string Name { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string AddressVillageHouse { get; set; }
        public string AddressRoadBlockSector { get; set; }
        public long? AddressPostOffice { get; set; }
        public string AddressPostCode { get; set; }
        public long? AddressUpazila { get; set; }
        public long AddressDistrict { get; set; }
        public long AddressCountry { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DonationSetting DonationSetting { get; set; }
        [NotMapped]
        public DonationCollection DonationCollection { get; set; }
        [NotMapped]
        public DonationPayable DonationPayable { get; set; }
    }
}
