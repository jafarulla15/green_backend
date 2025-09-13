namespace GreenLeafServiceHelper.ViewModels
{
    public class EducationBoardViewModel : BaseViewModel
    {
        public string PrevBoardUniversityNo { get; set; }
        public string PrevBoardUniversityName { get; set; }
        public List<long?> ClassSettingsId { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class EducationBoardDetailsViewModel : EducationBoardViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ClassNameFor { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
