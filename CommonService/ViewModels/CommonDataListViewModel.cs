using Common.EntityModels;

namespace Common.ViewModels
{
    public class CommonDataListViewModel
    {
        public List<Division> lstDivisions { get; set; }
        public List<District> lstDistricts { get; set; }
        public List<DistrictUpazila> lstUpazilas { get; set; }
        public List<RelationShip> lstRelationShips { get; set; }
        public List<Profession> lstProfessions { get; set; }
        public List<ClassGroup> lstClassGroups { get; set; }
        public List<Country> lstCountries { get; set; }
        public List<DistrictPostOffice> lstPostOffices { get; set; }
        public List<Campus> lstCampuses { get; set; }
        public List<Institute> lstInstitute { get; set; }
        public List<Designation> lstEmployeeDesignations { get; set; }
        public List<Subject> lstSubjects { get; set; }
        public List<ShiftSection> lstShiftSection { get; set; }
        public List<ClassSubjectViewModel> lstClassSubjects { get; set; }
        public List<ClassSetting> lstClassSetting { get; set; }
        public List<ClassSettingDetailsViewModel> lstClassSettingDetails { get; set; }
        public List<ClassName> lstClassName { get; set; }
        public List<MonthlyIncome> lstMonthlyIncomes { get; set; }
        public List<AcademicYear> lstAcademicYears { get; set; }
        public List<EducationBoard> lstEducationBoards { get; set; }
        public List<AcademicInstitute> lstAcademicInstitutes { get; set; }
        public List<ClassPeriod> lstClassPeriod { get; set; }
        public List<Employee> lstTeachers { get; set; }
        public List<ExamName> lstExamName { get; set; }
        public List<HolidayName> lstHolidayName { get; set; }
        public List<EmployeeType> lstEmployeeType { get; set; }
        public List<ClassSetting> lstPrevEduQualClassSetting { get; set; }
        public List<ClassSettingDetailsViewModel> lstPrevEduQualClassSettingDetails { get; set; }
    }
}
