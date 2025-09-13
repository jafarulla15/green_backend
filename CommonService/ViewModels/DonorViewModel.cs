using System;

namespace Common.ViewModels
{
    public class DonorViewModel: BaseViewModel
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
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class DonorDetailsViewModel: DonorViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string AddressPostOfficeName { get; set; }
        public string AddressUpazilaName { get; set; }
        public string AddressDistrictName { get; set; }
        public string AddressCountryName { get; set; }
        public string Address { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
