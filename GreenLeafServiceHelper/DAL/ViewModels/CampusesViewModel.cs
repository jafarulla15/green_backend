namespace GreenLeafServiceHelper.ViewModels
{
    public class CampusesViewModel : BaseViewModel
    {
        public string CampusNo { get; set; }
        public long? ParentId { get; set; }
        public string LogoImage { get; set; }
        public string NameCardImage { get; set; }
        public string CampusName { get; set; }
        public List<byte> CampusType { get; set; }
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
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsRowAction { get; set; }
        public string LogoImageName { get; set; }
        public string NameCardImageName { get; set; }
    }
    public class CampusesDetailsViewModel : CampusesViewModel
    {
        public string CampusEstablishedOnString { get; set; }
        public string Address { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusTypeName { get; set; }
        public string CampusLogoView { get; set; }
        public string NameCardImageView { get; set; }
    }
}
