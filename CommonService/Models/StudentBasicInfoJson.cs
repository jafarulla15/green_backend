using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
   public class StudentBasicInfoJson
    {
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string FatherName { get; set; }
        public long? FatherProfessionId { get; set; }
        public long? FatherIncomeId { get; set; }
        public string FatherMobileNo { get; set; }
        public string FatherEmail { get; set; }
        public string MotherName { get; set; }
        public string MotherMobileNo { get; set; }
        public string MotherEmail { get; set; }
        public long? MotherIncomeId { get; set; }
        public long? MotherProfessionId { get; set; }
        public byte CitizenshipStatusId { get; set; }
        public long BirthCountryId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string BirthRegNo { get; set; }
        public string PassportNo { get; set; }
        public decimal? Height { get; set; }
        public long NationalityId { get; set; }
        public string CitizenCertificateNo { get; set; }
        public string BirthDistrictId { get; set; }
        public  byte GenderId { get; set; }
        public string NationalId { get; set; }
        public byte? BloodGroupId { get; set; }
        public byte ReligionId { get; set; }
        
    }
}
