using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ShiftSection : BaseModel
    {
        public string ShiftSectionNo { get; set; }
        public string ShiftSectionName { get; set; }
        public string ShiftSectionKey { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public ClassPeriod ClassPeriod { get; set; }
        [NotMapped]
        public ClassRoutine ClassRoutine { get; set; }

        [NotMapped]
        public EmployeeAttendance EmployeeAttendance { get; set; }
    }
}
