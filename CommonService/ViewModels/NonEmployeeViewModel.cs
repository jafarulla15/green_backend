using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class NonEmployeeViewModel: BaseViewModel
    {
        public NonEmployeeViewModel()
        {
            EduQual = new List<EmployeeEduQualViewModel>();
        }
        public string NonEmployeeNo { get; set; }
        public string Name { get; set; }
        public byte NonEmployeeType { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string EducationalQualification { get; set; }
        public List<EmployeeEduQualViewModel> EduQual { get; set; }
        public string InstituteName { get; set; }
        public long DesignationId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public byte ReligionId { get; set; }
        public long NationalityId { get; set; }
        public string NationalIdNo { get; set; }
        public string PresentVillageHouse { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public long PresentPostOffice { get; set; }
        public string PresentPostCode { get; set; }
        public long PresentUpazila { get; set; }
        public long PresentDistrict { get; set; }
        public bool? IsInternalExaminer { get; set; }
        public long? EmployeeIdOrExternalId { get; set; }
        public string RejectReason { get; set; }
        public string PersonDeatils { get; set; }
    }
    public class NonEmployeeTableDataViewModel : NonEmployeeViewModel
    {
        public bool IsDeletable { get; set; }
        public string StatusName { get; set; }
        public string DesignationName { get; set; }
        public string ExpertOfSubjectName { get; set; }
        public string DateOfBirthString { get; set; }
        public string ReligionName { get; set; }
        public string NationalityName { get; set; }
        public string Address { get; set; }
        public string PresentPostOfficeName { get; set; }
        public string PresentUpazilaName { get; set; }
        public string PresentDistrictName { get; set; }
        public string NonEmployeeTypeName { get; set; }
    }
}