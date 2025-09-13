using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeRefPersonDetails : PrimaryKeyModel
    {
        public long EmployeeId { get; set; }
        public long ReletionShipId { get; set; }
        public string RefPersonName { get; set; }
        public long ProfessionId { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public long CountryId { get; set; }
        public long DistictId { get; set; }
        public long PoliceStationId { get; set; }
        public long PostOffice { get; set; }
        public string PostCode { get; set; }
        public string RoadBlockSector { get; set; }
        public string HouseVillage { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
    }
}
