using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class ExaminerViewModel : BaseViewModel
    {
        public string ExaminerNo { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string Name { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string RejectReason { get; set; }
    }
    public class ExaminerTableDataViewModel: ExaminerViewModel
    {
        public string PersonTypeName { get; set; }
        public string StatusName { get; set; }
        public string EnrollmentDateString { get; set; }
        public string ExaminerName { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class PersonDetailsViewModel
    {
        public long Id { get; set; }
        public string No { get; set; }
        public string Name { get; set; }
        public string TypeName { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string EnrollmentDateString { get; set; }
        public List<EmployeeEduQualViewModel> EduQual { get; set; }
        public string InstituteName { get; set; }
        public string DesignationName { get; set; }
        public string DateOfBirthString { get; set; }
        public string ReligionName { get; set; }
        public string NationalityName { get; set; }
        public string NationalIdNo { get; set; }
        public string PresentVillageHouse { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public string PresentPostOffice { get; set; }
        public string PresentPostCode { get; set; }
        public string PresentUpazila { get; set; }
        public string PresentDistrict { get; set; }
        public string RejectReason { get; set; }
        public string PersonDeatils { get; set; }
        public string StatusName { get; set; }
        public string PassportNo { get; set; }
        public string GenderName { get; set; }
        public string BloodGroupName { get; set; }
        public string ActionHistory { get; set; }
    }
}