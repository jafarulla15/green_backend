namespace GreenLeafServiceHelper.ViewModels
{
    public class AcademicYearViewModel : BaseViewModel
    {
        public string AcademicYearNo { get; set; }
        public string YearName { get; set; }
        public bool Admissible { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class AcademicYearDetailsViewModel : AcademicYearViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string StartDateString { get; set; }
        public string EndDateString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
