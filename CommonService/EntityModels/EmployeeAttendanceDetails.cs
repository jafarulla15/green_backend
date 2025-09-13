using Common.Models;

namespace Common.EntityModels
{
    public class EmployeeAttendanceDetails : PrimaryKeyModel
    {
        public long EmployeeAttendenceId { get; set; }
        public long EmployeeId { get; set; }
        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
        //public byte DayTypeId { get; set; }
        public byte TypeId { get; set; }
        public byte StatusId { get; set; }
    }
}
