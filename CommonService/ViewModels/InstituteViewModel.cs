using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    //this is old
    public class InstituteViewModel: BaseViewModel
    {
        public string InstituteNo { get; set; }
        public List<byte> InstituteTypeId { get; set; }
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
        public string LogoImageName { get; set; }
        public string NameCardImageName { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class InstituteDetailsViewModel: InstituteViewModel
    {
        public string Address { get; set; }
        public string InstituteTypeName { get; set; }
        public string StatusName { get; set; }
        public string EstablishedOnString { get; set; }
        public string RegisteredDateString { get; set; }
        public string AddressPostOfficeString { get; set; }
        public string AddressUpazilaString { get; set; }
        public string AddressDistrictString { get; set; }
        public string InstituteLogoView { get; set; }
        public string NameCardImageView { get; set; }
    }
}
