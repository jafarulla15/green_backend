using Common.EntityModels;

namespace Common.ViewModels
{
    public class ReportingDataFromServiceHelperViewModel
    {
        public List<User> UserList { get; set; }
        public ReportTemplate ReportTemplate { get; set; }
        public CampusesDetailsViewModel Campus { get; set; }
        public List<AcademicYear> AcademicYears { get; set; }
    }
}
