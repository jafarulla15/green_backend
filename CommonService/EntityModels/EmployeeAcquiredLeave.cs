using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeAcquiredLeave : BaseModel
    {
        public string EmployeeAcquiredLeaveNo { get; set; }
        public long EmployeeId { get; set; }
        public long LeaveSettingId { get; set; }
        public DateTime AppliedDate { get; set; }
        public long LeaveNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal AcquiredLeave { get; set; }
        public byte Status { get; set; }
    }
}
