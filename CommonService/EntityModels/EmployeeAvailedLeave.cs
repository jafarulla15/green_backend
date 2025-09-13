using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeAvailedLeave : BaseModel
    {
        public string EmployeeAvailedLeaveNo { get; set; }
        public long LeaveNameId { get; set; }
        public long EmployeeId { get; set; }
        public DateTime AvailedFrom { get; set; }
        public DateTime AvailedTo { get; set; }
        public byte Status { get; set; }
    }
}
