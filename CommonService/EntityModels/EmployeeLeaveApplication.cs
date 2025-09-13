using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeLeaveApplication : BaseModel
    {
        public string EmployeeLeaveApplicationNo { get; set; }
        public long AppliedTo { get; set; }
        public long LeaveNameId { get; set; }
        public long EmployeeId { get; set; }
        public DateTime AppliedFromDate { get; set; }
        public DateTime AppliedToDate { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public DateTime? RecommandFrom { get; set; }
        public DateTime? RecommandTo { get; set; }
        public DateTime? ApprovedForm { get; set; }
        public DateTime? ApprovedTo { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
