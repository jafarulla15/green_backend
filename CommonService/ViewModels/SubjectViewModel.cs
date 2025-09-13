namespace Common.ViewModels
{
    public class SubjectViewModel : BaseViewModel
    {
        public string SubjectNo { get; set; }
        public string SubjectName { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class SubjectDetailsViewModel : SubjectViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
