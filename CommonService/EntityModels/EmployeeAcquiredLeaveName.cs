using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeAcquiredLeaveName : BaseModel
    {
        public string EmployeeAcquiredLeaveNameNo { get; set; }
        public string Name { get; set; }
        public string Sequence { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeAcquiredLeaveSetting EmployeeAcquiredLeaveSetting { get; set; }
        [NotMapped]
        public EmployeeAcquiredLeave EmployeeAcquiredLeave { get; set; }
        [NotMapped]
        public EmployeeAvailedLeave EmployeeAvailedLeave { get; set; }
        [NotMapped]
        public EmployeeLeaveApplication EmployeeLeaveApplication { get; set; }
    }
}
