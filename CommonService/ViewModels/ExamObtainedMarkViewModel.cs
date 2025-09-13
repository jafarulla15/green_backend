using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExamObtainedMarkViewModel: BaseViewModel
    {
        public string ExamObtainedNo { get; set; }
        public List<ExamObtainedMarkDetailsViewModel> ObtainedMarkDetails { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectReason { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? PublishedBy { get; set; }
        public DateTime? PublishedDate { get; set; }
    }
    public class ExamObtainedMarkTableDataViewModel : ExamObtainedMarkViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ExamApplicableName { get; set; }
        public string AcademicYearName { get; set; }
        public string ExamName { get; set; }
        public string ClassName { get; set; }
        public bool IsActionPerformable { get; set; }
        public bool IsHeadOfCommittee { get; set; }
    }
    public class ExamObtainedMarkForDetailsViewModel : ExamObtainedMarkTableDataViewModel
    {
        public List<SubjectWiseAllExaminerMarkDistribution> SubjectWiseAllExaminersMarks { get; set; }
        //public List<ExamObtainedMarkDetailsAddDataViewModel> ExamObtainedMarkDetails { get; set; }
    }
}
