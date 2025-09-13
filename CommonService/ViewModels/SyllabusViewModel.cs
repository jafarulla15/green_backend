using System.Collections.Generic;

namespace Common.ViewModels
{
    public class SyllabusViewModel: BaseViewModel
    {
        public string SyllabusNo { get; set; }
        public long ClassSubjectId { get; set; }
        public long ClassSettingId { get; set; }
        public long ValidFromAcademicYearId { get; set; }
        public long ValidToAcademicYearId { get; set; }
        public string SyllabusDescription { get; set; }
        public string TextBookRecommandation { get; set; }
        public string CourseDuration { get; set; }
        public List<BookRecommandationModel> BookRecommandations { get; set; }
        public List<SyllabusDescriptionModel> SyllabusDescriptions { get; set; }
    }
    public class SyllabusDescriptionModel
    {
        public long? ContentNo { get; set; }
        public string ContentName { get; set; }
        public long ExamApplicableId { get; set; }
        public string Description { get; set; }
        public List<MarkDistributionModel> MarkDistribution { get; set; }
    }
    public class BookRecommandationModel
    {
        public string BookName { get; set; }
    }
    public class MarkDistributionModel
    {
        public string SampleQestion { get; set; }
        public int TotalQuestion { get; set; }
        public int NoOfAnswer { get; set; }
        public int QuestionMark { get; set; }
    }
    public class SyllabusDetailsViewModel: SyllabusViewModel
    {
        public string ClassName { get; set; }
        public string ClassSubjectName { get; set; }
        public string ValidFromString { get; set; }
        public string ValidToString { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string ActionHistory { get; set; }
        public bool IsDeletable { get; set; }
        public long?[] Actions { get; set; }
        public long CreatedBy { get; set; }
    }
}
