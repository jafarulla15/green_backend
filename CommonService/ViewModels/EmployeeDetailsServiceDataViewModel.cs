using Common.EntityModels;

namespace Common.ViewModels
{
    public class EmployeeDetailsServiceDataViewModel
    {
        public long EmployeeTypeId { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string DesignationName { get; set; }
        public List<Profession> Profession { get; set; }
        public List<Country> Country { get; set; }
        public List<District> District { get; set; }
        public List<DistrictUpazila> DistrictUpazila { get; set; }
        public List<DistrictPostOffice> PostOffice { get; set; }
        public List<EducationBoard> EducationBoard { get; set; }
    }
}
