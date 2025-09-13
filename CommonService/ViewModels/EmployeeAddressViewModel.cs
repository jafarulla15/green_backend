using System;

namespace Common.ViewModels
{
    public class EmployeeAddressViewModel
    {
        public long? EmployeeAddressId { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long EmployeeId { get; set; }
        public string PresentVillageHouse { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public string PresentPostOffice { get; set; }
        public string PresentPostCode { get; set; }
        public string PresentUpazila { get; set; }
        public string PresentDistrict { get; set; }
        public string PermanentVillageHouse { get; set; }
        public string PermanentRoadBlockSector { get; set; }
        public string PermanentPostOffice { get; set; }
        public string PermanentPostCode { get; set; }
        public string PermanentUpazila { get; set; }
        public string PermanentDistrict { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
}
