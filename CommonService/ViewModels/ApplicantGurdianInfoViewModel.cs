using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ApplicantGurdianInfoViewModel
    {
        public long DistrictId { get; set; }
        public long UpazilaId { get; set; }
        public long PostOfficeId { get; set; }
        public int PostCode { get; set; }
        public string RoadBlockSector { get; set; }
        public string VillageHouse { get; set; }
        public long RelationShipId { get; set; }
        public string GuardianName { get; set; }
        public long ProfessionId { get; set; }
        public string otherProfession { get; set; }
        public string GurdianEmail { get; set; }
        public string mobileNo { get; set; }
        public long CountryId { get; set; }
    }
    public class ApplicantGurdianInfoDetailsViewModel: ApplicantGurdianInfoViewModel
    {
        public string PostCodeString { get; set; }
        public string DistrictName { get; set; }
        public string UpazilaName { get; set; }
        public string PostOfficeName { get; set; }
        public string RelationShipName { get; set; }
        public string ProfessionName { get; set; }
        public string CountryName { get; set; }
    }
}
