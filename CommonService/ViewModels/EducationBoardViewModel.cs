namespace Common.ViewModels
{
    public class EducationBoardViewModel : BaseViewModel
    {
        public string EducationBoardNo { get; set; }
        public string BoardUniversityName { get; set; }
        public byte BoardOrUniversityType { get; set; }
        public string Note { get; set; }
    }
    public class EducationBoardDetailsViewModel : EducationBoardViewModel
    {
        public string BoardOrUniversityTypeName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
