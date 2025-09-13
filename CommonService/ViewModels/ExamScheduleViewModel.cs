using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class ExamScheduleViewModel: BaseViewModel
    {
        public string ExamScheduleNo { get; set; }
        public long ApplicableExamId { get; set; }
        public List<ExamScheduleDetailsModel> ExamScheduleDetails { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? SubmittedBy { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public long? CanceledBy { get; set; }
        public DateTime? CanceledDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectReason { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public bool IsActionPerformable { get; set; }
        public bool IsHeadOfCommittee { get; set; }
    }
    public class ExamScheduleDetailsModel
    {
        public long ExamSubjectId { get; set; }
        public DateTime ExamDate { get; set; }
        public TimeSpan ExamStartTime { get; set; }
        public TimeSpan ExamEndTime { get; set; }
        public byte SubjectStatus { get; set; }
    }
}
