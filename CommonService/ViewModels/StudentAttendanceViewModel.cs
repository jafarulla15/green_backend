using Common.EntityModels;

namespace Common.ViewModels
{
    public class StudentAttendanceViewModel : BaseViewModel
    {
        public long ClassRoutineDetailsId { get; set; }
        public bool HasAttendanceOnThisDay { get; set; }
        public DateTime Date { get; set; }
        public List<SequenceDetails> sequenceDetails { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class StudentAttendenceSheet : StudentAttendanceViewModel
    {
        public StudentAttendenceSheet()
        {
            AttendenceSequence = new List<ValueAndId>();
            Students = new List<StudentWithAttendanceStatus>();
        }
        public string TeacherName { get; set; }
        public string ClassName { get; set; }
        public string AttendenceDate { get; set; }
        public string CampusName { get; set; }
        public string InstituteName { get; set; }
        public string PeriodName { get; set; }
        public string ShiftName { get; set; }
        public string DateString { get; set; }
        public bool HasAttendanceOnThisDay { get; set; }
        public List<StudentWithAttendanceStatus> Students { get; set; }
        public List<ValueAndId> AttendenceSequence { get; set; }
    }
    public class StudentWithAttendanceStatus : StudentsViewModel
    {
        public long AttendanceId { get; set; }
        public byte SequenceId { get; set; }
        public string SequenceName { get; set; }
    }
    public class StudentAttendenceTableViewModel : StudentAttendanceViewModel
    {
        public string CampusName { get; set; }
        public string InstituteName { get; set; }
        public string StatusName { get; set; }
        public string DateString { get; set; }
        public string ShiftName { get; set; }
        public int ClassCount { get; set; }
        public List<StudentAttenceSummeryViewModel> Summery { get; set; }
    }
    public class StudentAttenceSummeryViewModel
    {
        public byte SequenceId { get; set; }
        public int Count { get; set; }
    }
    public class StudentAttendanceDetailsViewModel
    {
        public string SequenceName { get; set; }
        public int SequenceCount { get; set; }
        public string Date { get; set; }
        public byte SequenceId { get; set; }
        public string UpdatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public List<StudentWithAttendanceStatus> Students { get; set; }
    }
}
