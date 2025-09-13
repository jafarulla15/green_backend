using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class ExamSettingViewModel: BaseViewModel
    {
        public string ExamSettingNo { get; set; }
        public byte ExamNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public byte? ApplicableMonthId { get; set; }
        public byte ClassNameId { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime ValidToDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string RejectReason { get; set; }
        public bool IsPublish { get; set; }
        public List<ExamSettingTableDataViewModel> ExamSettingDetails { get; set; }
    }
    public class ExamSettingTableDataViewModel : ExamSettingViewModel
    {
        public long?[] Actions { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public long? ExamSettingId { get; set; }
        public long? ClassSubjectId { get; set; }
        public string MarkDetails { get; set; }
        public MarkDistribution MarkDistribution { get; set; }
        public decimal? FullMarks { get; set; }
        public string ClassName { get; set; }
        public string ClassSubjectName { get; set; }
        public string ExamName { get; set; }
        public string ClassSubjectNo { get; set; }
        public string ClassSubjectCode { get; set; }
        public string ApplicableTypeName { get; set; }
        public string ValidFromDateString { get; set; }
        public string ValidToDateString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
        public string MonthName { get; set; }
    }
    public class ExamSettingAddMarkViewModel : ExamSettingTableDataViewModel
    {
        public ExamSettingAddMarkViewModel()
        {
            ClassSubjects = new List<ClassSubjectMarkDistrubutionViewModel>();
        }
        public List<ClassSubjectMarkDistrubutionViewModel> ClassSubjects { get; set; }
    }
}
