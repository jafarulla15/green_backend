using Common.Models;

namespace Common.EntityModels
{
    public partial class StudentAttendance : BaseModel
    {
        public string AttendanceDetails { get; set; }
        public DateTime Date { get; set; }
        public byte Status { get; set; }
    }
    public class StudentAttendanceDetails
    {
        public long ClassRoutineDetailsId { get; set; }
        public List<SequenceDetails> SequenceDetails { get; set; }
    }
    public class SequenceDetails
    {
        public long StudentId { get; set; }
        public byte Sequence { get; set; }
    }
}
