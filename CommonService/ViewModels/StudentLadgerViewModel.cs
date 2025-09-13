using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class StudentLadgerViewModel
    {
        public long StudentId { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public string StudentNo { get; set; }
        public string StudentName { get; set; }
        public Address Address { get; set; }
        public string ClassRoll { get; set; }
        public string ClassName { get; set; }
        public string MobileNo { get; set; }
        public string FathersName { get; set; }
        public decimal Balance { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
    }
    public class Address
    {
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
    }
}
