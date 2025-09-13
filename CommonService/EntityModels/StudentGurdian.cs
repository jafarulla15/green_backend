using Common.Models;

namespace Common.EntityModels
{
    public class StudentGurdian : BaseModel
    {
        public string StudentGurdianNo { get; set; }
        public long StudentId { get; set; }
        public long DistrictId { get; set; }
        public long UpazilaId { get; set; }
        public long PostOfficeId { get; set; }
        public string PostCode { get; set; }
        public string RoadBlockSector { get; set; }
        public string VillageHouse { get; set; }
        public long RelationShipId { get; set; }
        public string GuardianName { get; set; }
        public long ProfessionId { get; set; }
        public string otherProfession { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public long CountryId { get; set; }
        public byte Status { get; set; }
    }
}
