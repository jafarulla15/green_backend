using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
  public  class StudentAddressViewModel
    {
        public long? StudentAddressId { get; set; }
        public long? StudentId { get; set; }
        public string PresentVillageHouse { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public long PresentPostOffice { get; set; }
        public string PresentPostCode { get; set; }
        public long PresentUpazila { get; set; }
        public long PresentDistrict { get; set; }
        public string PermanentVillageHouse { get; set; }
        public string PermanentRoadBlockSector { get; set; }
        public long PermanentPostOffice { get; set; }
        public string PermanentPostCode { get; set; }
        public long PermanentUpazila { get; set; }
        public long PermanentDistrict { get; set; }
        public byte? Status { get; set; }
    }
    public class StudentAddressDetailsViewModel: StudentAddressViewModel
    {
        public string PresentPostOfficeName { get; set; }
        public string PresentUpazilaName { get; set; }
        public string PresentDistrictName { get; set; }
        public string PermanentPostOfficeName { get; set; }
        public string PermanentUpazilaName { get; set; }
        public string PermanentDistrictName { get; set; }
    }
}
