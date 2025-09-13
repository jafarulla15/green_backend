namespace GreenLeafServiceHelper.ViewModels
{
    public class AcademicInstituteViewModel : BaseViewModel
    {
        public string InstituteNo { get; set; }
        public string AcademicInstituteName { get; set; }
        public string Address { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class AcademicInstituteDetailsViewModel : AcademicInstituteViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
    }
}
