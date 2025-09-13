namespace Common.ViewModels
{
    public class ClassGroupViewModel : BaseViewModel
    {
        public string ClassGroupNo { get; set; }
        public string GroupName { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class ClassGroupDetailsViewModel : ClassGroupViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
