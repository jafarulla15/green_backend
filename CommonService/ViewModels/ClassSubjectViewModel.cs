namespace Common.ViewModels
{
    public class ClassSubjectViewModel : BaseViewModel
    {
        public string ClassSubjectNo { get; set; }
        public long SubjectId { get; set; }
        public long ClassSettingId { get; set; }
        public string SubjectCode { get; set; }
        public string Note { get; set; }
        public string ClassName { get; set; }
        public string SubjectNo { get; set; }
        public string SubjectName { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class ClassSubjectDetailsViewModel : ClassSubjectViewModel
    {
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class ClassSubjectMarkDistrubutionViewModel : ClassSubjectViewModel
    {
        public long ExamSettingDetailsId { get; set; }
        public bool IsComplete { get; set; }
    }
}
