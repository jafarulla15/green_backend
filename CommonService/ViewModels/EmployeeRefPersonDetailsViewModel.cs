using System;

namespace Common.ViewModels
{
    public class EmployeeRefPersonDetailsViewModel
    {
        public long? RefPersonId { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long EmployeeId { get; set; }
        public long ReletionShipId { get; set; }
        public string ReletionShip { get; set; }
        public string RefPersonName { get; set; }
        public long ProfessionId { get; set; }
        public string Profession { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public long CountryId { get; set; }
        public string Country { get; set; }
        public long DistictId { get; set; }
        public string Distict { get; set; }
        public long PoliceStationId { get; set; }
        public string PoliceStation { get; set; }
        public long PostOffice { get; set; }
        public string PostOfficeName { get; set; }
        public string PostCode { get; set; }
        public string RoadBlockSector { get; set; }
        public string HouseVillage { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
}
