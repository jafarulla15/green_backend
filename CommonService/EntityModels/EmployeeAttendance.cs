using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeAttendance : BaseModel
    {
        public string EmployeeAttendanceNo { get; set; }
        public long? ShiftSectionId { get; set; }
        public long AcademicYearId { get; set; }
        public DateTime Date { get; set; }
        public byte DayTypeId { get; set; }
        public byte Status { get; set; }
    }
}
