using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
   public class StudentGuardianDetailsJson
    {
        public long DistrictId { get; set; }
        public long UpazilaId { get; set; }
        public long PostOfficeId { get; set; }
        public long RelationShipId { get; set; }
        public long ProfessionId { get; set; }
        public long CountryId { get; set; }
        public string GuardianName { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string RoadBlockSector { get; set; }
        public string PostCode { get; set; }
        public string VillageHouse { get; set; }
    }
}
