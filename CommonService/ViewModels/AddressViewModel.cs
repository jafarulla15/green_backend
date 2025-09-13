using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class AddressViewModel
    {
        public long? Country { get; set; }
        public string District { get; set; }
        public long? Upazila { get; set; }
        public long? PostOffice { get; set; }
        public string PostCode { get; set; }
        public string VillageHouse { get; set; }
        public string RoadBlockSector { get; set; }
    }
    public class ApplicantAddressViewModel
    {
        public string PresentVillageHouse { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public long PresentPostOfficeId { get; set; }
        public string PresentPostCode { get; set; }
        public long PresentUpazilaId { get; set; }
        public long PresentDistrictId { get; set; }
        public string PermanentVillageHouse { get; set; }
        public string PermanentRoadBlockSector { get; set; }
        public long PermanentPostOfficeId { get; set; }
        public string PermanentPostCode { get; set; }
        public long PermanentUpazilaId { get; set; }
        public long PermanentDistrictId { get; set; }
    }
    public class ApplicantAddressDetailsViewModel
    {
        public string PresentVillageHouse { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public string PresentPostOfficeName { get; set; }
        public string PresentPostCode { get; set; }
        public string PresentUpazilaName { get; set; }
        public string PresentDistrictName { get; set; }
        public string PermanentVillageHouse { get; set; }
        public string PermanentRoadBlockSector { get; set; }
        public string PermanentPostOfficeName { get; set; }
        public string PermanentPostCode { get; set; }
        public string PermanentUpazilaName { get; set; }
        public string PermanentDistrictName { get; set; }
    }
}
