using Common.Models;

namespace Common.EntityModels
{
    public class EmployeeAttendanceTimeSchedule : BaseModel
    {
        public string EmployeeAttendanceTimeScheduleNo { get; set; }
        public TimeSpan EntryTimeStart { get; set; }
        public TimeSpan OfficeTimeStart { get; set; }
        public TimeSpan LateCountStart { get; set; }
        public TimeSpan LateCountEnd { get; set; }
        public TimeSpan OutTimeStart { get; set; }
        public TimeSpan OfficeTimeEnd { get; set; }
        public TimeSpan OutTimeEnd { get; set; }
        public byte Status { get; set; }
    }
}
