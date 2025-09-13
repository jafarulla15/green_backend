using Common.Models;

namespace Common.EntityModels
{
    public class StudentLeaveApplication : BaseModel
    {
        public string StudentLeaveApplicationNo { get; set; }
        public DateTime ApplicationDate { get; set; }
        public DateTime AppliedFromDate { get; set; }
        public DateTime AppliedToDate { get; set; }
        public long AppliedTo { get; set; }
        public long StudentId { get; set; }
        public string LeaveSubject { get; set; }
        public DateTime? ApprovedFrom { get; set; }
        public DateTime? ApprovedTo { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
