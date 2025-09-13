using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class ExamQuestionViewModel: BaseViewModel
    {
        public string ExamQuestionNo { get; set; }
        public long ExamApplicableId { get; set; }
        public long AcademicYearId { get; set; }
        public long ClassSubjectId { get; set; }
        public string Question { get; set; }
        public string RejectReason { get; set; }
    }
    public class ExamQuestionDetailsViewModel: ExamQuestionViewModel
    {
        public long?[] Actions { get; set; }
        public string CampusName { get; set; }
        public string AcademicYearName { get; set; }
        public string InstituteName { get; set; }
        public string ClassName { get; set; }
        public string ExamName { get; set; }
        public string ClassSubjectName { get; set; }
        public string InstituteLogoView { get; set; }
        public string CampusLogoView { get; set; }
        public string ClassLevel { get; set; }
        public string ClassGroup { get; set; }
        public string ExamDuration { get; set; }
        public decimal TotalMark { get; set; }
        public string StatusName { get; set; }
        public bool? IsDeletable { get; set; }
        public Question WritterQuestion { get; set; }
        public List<MainQuestion> MainQuestion { get; set; }
        public bool IsActionPerformable { get; set; }
        public bool IsHeadOfCommittee { get; set; }
        public bool IsModerated { get; set; }
    }
    public class Question
    {
        public string WritterQuestion { get; set; }
        public string VivaQuestion { get; set; }
        public string IncourseQuestion { get; set; }
        public string TutorialQuestion { get; set; }
        public string McqQuestion { get; set; }
    }
    public class MainQuestion
    {
        public byte QuestionType { get; set; }
        public string Question { get; set; }
        public decimal Mark { get; set; }
        public bool HasSubQues { get; set; }
        public List<SubQuestion> Option { get; set; }
    }
    public class SubQuestion
    {
        public string OptionNo { get; set; }
        public string Question { get; set; }
        public decimal? Mark { get; set; }
    }
}
