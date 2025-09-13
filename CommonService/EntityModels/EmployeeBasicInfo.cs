using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeBasicInfo : PrimaryKeyModel
    {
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
}
