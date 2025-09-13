using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ClassPeriod : BaseModel
    {
        public string PeriodName { get; set; }
        public byte PeriodSequence { get; set; }
        public string ClassPeriodNo { get; set; }
        public string PeriodKey { get; set; }
        public long ShiftId { get; set; }
        public TimeSpan PeriodFromTime { get; set; }
        public TimeSpan PeriodEndTime { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public ClassRoutineDetails ClassRoutineDetails { get; set; }
        //[NotMapped]
        //public StudentAttendance StudentAttendance { get; set; }
    }
}
