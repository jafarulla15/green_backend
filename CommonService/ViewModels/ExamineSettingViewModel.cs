using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class ExamineSettingViewModel: BaseViewModel
    {
        public string ExamineSettingNo { get; set; }
        public long ApplicableExamId { get; set; }
        public long? AcademicYearId { get; set; }
        public long? ClassSettingId { get; set; }
        public List<ExamineExaminerSettingDetails> SettingDetails { get; set; }
        public string RejectReason { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsPublish { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class ExamineExaminerSettingDetails
    {
        public long ClassSubjectId { get; set; }
        public List<ExaminerInExamineViewModel> Examiners { get; set; }
    }
    public class ExamineExaminerSettingDetailsViewModel
    {
        public string ClassSubjectName { get; set; }
        public List<ExaminerInExamineDetailsViewModel> Examiners { get; set; }
    }
    public class ExamineSettingTableDataViewModel : ExamineSettingViewModel
    {
        public int NumberOfSubject { get; set; }
        public string InstituteName { get; set; }
        public string ClassName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ExamName { get; set; }
        public string AcademicYearName { get; set; }
        public bool IsDeletable { get; set; }
        public bool IsActionPerformable { get; set; }
        public bool IsHeadOfCommittee { get; set; }
        public List<ExamineExaminerSettingDetailsViewModel> ExamineExaminerSettingDetails { get; set; }
    }
    //public class ExamineSettingPublishViewModel : ExamineSettingTableDataViewModel
    //{
    //    public ExamineSettingPublishViewModel()
    //    {
    //        ClassName = new List<ClassExamineAssignViewModel>();
    //    }
    //    public List<ClassExamineAssignViewModel> ClassName { get; set; }
    //}
    public class ExaminerInExamineViewModel
    {
        public byte ExaminerType { get; set; }
        public long ExaminerId { get; set; }
    }
    public class ExaminerInExamineDetailsViewModel
    {
        public string ExaminerTypeName { get; set; }
        public string ExaminerName { get; set; }
    }
    public class ApplicableExamSearchViewModel
    {
        public long AcademicYearId { get; set; }
        public long ClassNameId { get; set; }
        public long ClassSettingId { get; set; }
        public long? ClassSubjectId { get; set; }
        public long? ExamApplicableId { get; set; }
    }
}
