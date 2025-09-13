namespace GreenLeafServiceHelper.ViewModels
{
    public class ApplicantBasicInfoViewModel
    {
        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string FatherName { get; set; }
        public long BirthCountryId { get; set; }
        public string BirthDistrictId { get; set; }
        public string FatherMobileNo { get; set; }
        public string FatherEmail { get; set; }
        public long? MotherIncomeId { get; set; }
        public string FatherIncomeName { get; set; }
        public long? FatherIncomeId { get; set; }
        public string FatherProfessionName { get; set; }
        public string MotherName { get; set; }
        public long FatherProfessionId { get; set; }
        public byte GenderId { get; set; }
        public long MotherProfessionId { get; set; }
        public string MotherMobileNo { get; set; }
        public string MotherEmail { get; set; }
        public string MotherIncomeName { get; set; }
        public long NationalityId { get; set; }
        public byte CitizenshipStatusId { get; set; }
        public string CitizenCertificateNo { get; set; }
        public string BirthCountryName { get; set; }
        public string BirthDistrictName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string DateOfBirthString { get; set; }
        public string GenderName { get; set; }
        public string BirthRegNo { get; set; }
        public string NationalID { get; set; }
        public string PassportNo { get; set; }
        public byte? BloodGroupId { get; set; }
        public string Height { get; set; }
        public byte ReligionId { get; set; }
    }
    public class ApplicantBasicInfoDetailsViewModel : ApplicantBasicInfoViewModel
    {
        public string FatherIncome { get; set; }
        public string FatherProfession { get; set; }
        public string MotherProfession { get; set; }
        public string MotherIncome { get; set; }
        public string Nationality { get; set; }
        public string CitizenshipStatus { get; set; }
        public string BloodGroup { get; set; }
        public string Religion { get; set; }
    }
}
