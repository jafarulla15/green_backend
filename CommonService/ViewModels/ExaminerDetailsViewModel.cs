using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class ExaminerDetailsViewModel: BaseViewModel
    {
        public ExaminerDetailsViewModel()
        {
            EduQual = new List<EmployeeEduQualViewModel>();
        }
        public string Name { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string EducationalQualification { get; set; }
        public List<EmployeeEduQualViewModel> EduQual { get; set; }
        public string InstituteName { get; set; }
        public long? DesignationId { get; set; }
        public List<int?> ExpertOfSubject { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public long? ReligionId { get; set; }
        public long? NationalityId { get; set; }
        public string NationalIdNo { get; set; }
        public string PresentVillageHouse { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public long? PresentPostOffice { get; set; }
        public string PresentPostCode { get; set; }
        public bool? IsInternalExaminer { get; set; }
        public long? EmployeeIdOrExternalId { get; set; }
        public string PresentDistrictName { get; set; }
        public string PresentPostOfficeName { get; set; }
        public string PresentUpazilaName { get; set; }
    }
}
