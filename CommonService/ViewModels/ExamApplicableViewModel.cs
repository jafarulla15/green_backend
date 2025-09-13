using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExamApplicableViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string ExamApplicableNo { get; set; }
        public long AcademicYearId { get; set; }
        public DateTime ApplicableDate { get; set; }
        public long ExamSettingId { get; set; }
        public string ApplicableDetails { get; set; }
        public byte Status { get; set; }
    }
    public class ExamApplicableDetailsViewModel: ExamApplicableViewModel
    {
        public string Name { get; set; }
        public string AcademicYearName { get; set; }
        public string ClassName { get; set; }
        public string ExamName { get; set; }
        public string ClassSubjectName { get; set; }
        public int NumberOfSubject { get; set; }
        public string StatusName { get; set; }
        public string ApplicableDateString { get; set; }
        public string ApplicableMonthName { get; set; }
        public string ApplicableTypeName { get; set; }
        public List<ApplicableDetailsViewModel> ApplicableDetailsViewModels { get; set; }
        public List<MarkDistributionViewModel> MarkDistributionDetails { get; set; }
        public long? ClassSettingId { get; set; }
    }
    public class MarkDistributionViewModel
    {
        public string SubjectNo { get; set; }
        public string SubjectName { get; set; }
        public String SubjectCode { get; set; }
        public MarkDistribution MarkDistributions { get; set; }
    };
    public class ApplicableDetails
    {
        public long ClassSubjectId { get; set; }
        public decimal FullMark { get; set; }
        public ExamScheduleAndMark ExamScheduleAndMark { get; set; }
    }
    public class ApplicableDetailsViewModel
    {
        public long Id { get; set; }
        public string ClassSubjectName { get; set; }
    }
}
