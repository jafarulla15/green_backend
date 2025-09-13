using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExamObtainedMarkDetailsViewModel
    {
        public long ClassSubjectId { get; set; }
        public List<ExaminerMarkDistribution> ExaminerMarkDistribution { get; set; }
        public byte Status { get; set; }
    }
    public class ExamObtainedMarkDetailsRowAction 
    {
        public long ExamobtainedMarkId { get; set; }
        public long ExaminerId { get; set; }
        public long ClassSubjectId { get; set; }
        public byte Status { get; set; }
    }
    public class ExaminerMarkDistribution
    {
        public long ExaminerId { get; set; }
        public byte ExaminerTypeId { get; set; }
        public List<StudentMarkDistribution> StudentMarkDistribution { get; set; }
        public long SavedBy { get; set; }
        public DateTime SavedDate { get; set; }
        public long? SubmittedBy { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public byte Status { get; set; }
    }
    public class StudentMarkDistribution
    {
        public long StudentId { get; set; }
        public MarkDistribution MarksObtainedDetails { get; set; }
        public byte Status { get; set; }
    }
    public class ExamObtainedMarkDetailsAddDataViewModel: ExamObtainedMarkDetailsViewModel
    {
        public long StudentId { get; set; }
        public string StudentName { get; set; }
        public long ExamApplicableId { get; set; }
        public long ExamObtainedMarkId { get; set; }
        public string RollNo { get; set; }
        public string StudentNo { get; set; }
        public MarkDistribution MarkDistribution { get; set; }
        public string ExaminerName { get; set; }
        public string ExaminerTypeName { get; set; }
        public long ExaminerId { get; set; }
        public List<MarkAndExaminer> MarkAndExaminers { get; set; } = new List<MarkAndExaminer>();
    }
    public class MarkAndExaminer
    {
        public MarkDistribution MarkDistribution { get; set; }
        public long ExaminerId { get; set; }
        public string ExaminerTypeName { get; set; }
    }
    public class MarkDistribution
    {
        public decimal? Written { get; set; } = 0;
        public decimal? Mcq { get; set; } = 0;
        public decimal? InCourse { get; set; } = 0;
        public decimal? Tutorial { get; set; } = 0;
        public decimal? Viva { get; set; } = 0;
    }
    public class SubjectWiseAllExaminerMarkDistribution
    {
        public long SubjectId { get; set; }
        public string SubjectNo { get; set; }
        public string SubjectCode { get; set; }
        public long ExaminerId { get; set; }
        public string ExaminerName { get; set; }
        public string ExaminerTypeName { get; set; }
        public string SubjectName { get; set; }
        public string StatusName { get; set; }
        public long SavedBy { get; set; }
        public bool IsMarkDistributable { get; set; }
        public bool IsEditable { get; set; }
        public byte Status { get; set; }
    }
    public class MarkDistributionWithExaminer
    {
        public byte ExaminerTypeId { get; set; }
        public MarkDistribution Marks { get; set; }
    }
    public class ExaminerMarkdistributionSubWiseViewModel
    {
        public string StudentName { get; set; }
        public string RollNo { get; set; }
        public string StudentNo { get; set; }
        public List<MarkDistributionWithExaminer> MarkDistribution { get; set; }
    }
    public class ExaminerDetailsWithAction 
    {
        public string Name { get; set; }
        public byte ExaminerTypeId { get; set; }
        public string ExaminerType { get; set; }
        public string Mode { get; set; }
        public string SubmittedByName { get; set; }
        public string SubmittedDateString { get; set; }
        public string SavedByName { get; set; }
        public string SavedByDateSting { get; set; }
        public string StatusName { get; set; }
    }
    public class ObtainedMarkInterval
    {
        public byte ExaminerTypeId { get; set; }
        public decimal FullMark { get; set; }
    }
}
