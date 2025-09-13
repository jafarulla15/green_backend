using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeAcquiredLeaveSetting : BaseModel
    {
        public string EmployeeAcquiredLeaveSettingNo { get; set; }
        public long LeaveNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal AllocatedLeave { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeAcquiredLeave EmployeeAcquiredLeave { get; set; }
    }
}
