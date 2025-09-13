using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
  public  class StudentGurdianViewModel
    {
        public long? GurdianDetailsId { get; set; }
        public long? StudentId { get; set; }
        public string GuardianName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public long Profession { get; set; }
        public long RelationShip { get; set; }
        public string VillageHouse { get; set; }
        public string RoadBlockSector { get; set; }
        public long PostOffice { get; set; }
        public string PostCode { get; set; }
        public long DistrictUpazila { get; set; }
        public long District { get; set; }
        public long Country { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
    public class StudentGurdianDetailsViewModel: StudentGurdianViewModel
    {
        public string PostOfficeName { get; set; }
        public string DistrictUpazilaName { get; set; }
        public string DistrictName { get; set; }
        public string RelationShipName { get; set; }
        public string CountryName { get; set; }
        public string ProfessionName { get; set; }
    }
}
