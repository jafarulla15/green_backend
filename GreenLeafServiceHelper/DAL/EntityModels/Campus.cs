using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class Campus : PrimaryKeyModel
    {
        public long InstituteId { get; set; }
        public long? ParentId { get; set; }
        public string CampusNo { get; set; }
        public string LogoImage { get; set; }
        public string NameCardImage { get; set; }
        public string CampusName { get; set; }
        public string CampusType { get; set; }
        public DateTime CampusEstablishedOn { get; set; }
        public string CampusTelephoneNo { get; set; }
        public string CampusMobileNo { get; set; }
        public string CampusEmail { get; set; }
        public string EmailForSystemGeneratedMail { get; set; }
        public string PasswordForSystemGeneratedMail { get; set; }
        public string CampusWebAddress { get; set; }
        public string CampusRegistrationNo { get; set; }
        public DateTime CampusRegisteredDate { get; set; }
        public long? AddressCountry { get; set; }
        public long? AddressUpazila { get; set; }
        public long? AddressDistrict { get; set; }
        public string OtherAddressUpazila { get; set; }
        public string OotherAddressDistrict { get; set; }
        public string AddressVillageHouse { get; set; }
        public string AddressRoadBlockSector { get; set; }
        public long AddressPostOffice { get; set; }
        public string AddressPostCode { get; set; }
        public byte Status { get; set; }
    }
}
