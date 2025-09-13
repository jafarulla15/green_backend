using System;

namespace Common.ViewModels
{
   public class StudentBasicInfoViewModel
    {
        public long StudentBasicInfoId { get; set; }
        public long? StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public long? FatherProfession { get; set; }
        public string FatherMobileNo { get; set; }
        public string FatherEmail { get; set; }
        public long FatherIncome { get; set; }
        public string MothersName { get; set; }
        public long? MothersProfession { get; set; }
        public string MothersMobileNo { get; set; }
        public long MotherIncome { get; set; }
        public string MotherEmail { get; set; }
        public long Nationality { get; set; }
        public byte CitizenshipStatus { get; set; }
        public string CitizenCertificateNo { get; set; }
        public long CountryOfBirth { get; set; }
        public string DistrictOfBirth { get; set; }
        public string OthersdistrictOfBirth { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte Gender { get; set; }
        public string GenderName { get; set; }
        public string BirthRegNo { get; set; }
        public string NationalIdno { get; set; }
        public string PassportNo { get; set; }
        public byte? BloodGroup { get; set; }
        public decimal? Height { get; set; }
        public byte Religion { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
    public class StudentBasicInfoDetailsViewModel: StudentBasicInfoViewModel
    {
        public string FatherProfessionName { get; set; }
        public string MothersProfessionName { get; set; }
        public string NationalityName { get; set; }
        public string CountryOfBirthName { get; set; }
        public string DistrictOfBirthName { get; set; }
        public string DateOfBirthString { get; set; }
        public string MotherIncomeName { get; set; }
        public string FatherIncomeName { get; set; }
    }
}
