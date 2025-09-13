using GreenLeafServiceHelper.EntityModels;

namespace GreenLeafServiceHelper.ViewModels
{
    public class CommonDataListViewModel
    {
        public List<Division> lstDivisions { get; set; }
        public List<District> lstDistricts { get; set; }
        public List<DistrictUpazila> lstUpazilas { get; set; }
        public List<RelationShip> lstRelationShips { get; set; }
        public List<Profession> lstProfessions { get; set; }
        public List<Country> lstCountries { get; set; }
        public List<DistrictPostOffice> lstPostOffices { get; set; }
        public List<Campus> lstCampuses { get; set; }
        public List<Institute> lstInstitute { get; set; }
        public List<Designation> lstEmployeeDesignations { get; set; }
        public List<Subject> lstSubjects { get; set; }
        public List<MonthlyIncome> lstMonthlyIncomes { get; set; }
        public List<AcademicYear> lstAcademicYears { get; set; }
        public List<EducationBoard> lstEducationBoards { get; set; }
        public List<AcademicInstitute> lstAcademicInstitutes { get; set; }
    }
}
