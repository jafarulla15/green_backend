using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeAddress : PrimaryKeyModel
    {
        public long EmployeeId { get; set; }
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
        public byte Status { get; set; }
    }
}
