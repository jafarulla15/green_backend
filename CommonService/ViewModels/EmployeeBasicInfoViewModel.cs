using System;

namespace Common.ViewModels
{
    public class EmployeeBasicInfoViewModel
    {
        public long? EmployeeBasicInfoId { get; set; }
        public long EmployeeId { get; set; }
        public string FathersName { get; set; }
        public byte FathersProfession { get; set; }
        public string MothersName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte ReligionId { get; set; }
        public long NationalityId { get; set; }
        public byte CitizenShipStatusId { get; set; }
        public long CountryOfBirthId { get; set; }
        public long? DistictOfBirthId { get; set; }
        public string OtherDistricOfBirth { get; set; }
        public byte GenderId { get; set; }
        public string BirthRegNo { get; set; }
        public string NationalIdno { get; set; }
        public string PassportNo { get; set; }
        public float Height { get; set; }
        public byte BloodGroupId { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
       
    }
    public class EmployeeBasicInfoDetailsViewModel : EmployeeBasicInfoViewModel
    {
        public string Religion { get; set; }
        public string Nationality { get; set; }
        public string CitizenShipStatus { get; set; }
        public string CountryOfBirth { get; set; }
        public string DistictOfBirth { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string FathersProfessionName { get; set; }
        public string DateOfBirthString { get; set; }
    }
}
