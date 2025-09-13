using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class Institute : PrimaryKeyModel
    {
        public string InstituteNo { get; set; }
        public string InstituteTypeId { get; set; }
        public string InstituteName { get; set; }
        public long? ParentId { get; set; }
        public string FounderName { get; set; }
        public DateTime EstablishedOn { get; set; }
        public string TelephoneNo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string EmailForSystemGeneratedMail { get; set; }
        public string PasswordForSystemGeneratedMail { get; set; }
        public string WebAddress { get; set; }
        public string RegistrationNo { get; set; }
        public DateTime RegisteredDate { get; set; }
        public string AddressVillageHouse { get; set; }
        public string AddressRoadBlockSector { get; set; }
        public long AddressPostOffice { get; set; }
        public string AddressPostCode { get; set; }
        public long AddressUpazila { get; set; }
        public long AddressDistrict { get; set; }
        public long AddressCountry { get; set; }
        public string OtherAddressUpazila { get; set; }
        public string OtherAddressDistrict { get; set; }
        public string LogoImage { get; set; }
        public string NameCardImage { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
    }
}
