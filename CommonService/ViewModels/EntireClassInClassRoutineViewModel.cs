using System;

namespace Common.ViewModels
{
    public class EntireClassInClassRoutineViewModel
    {
        public long? ClassRoutineDetailsId { get; set; }
        public long ClassSettingId { get; set; }
        public long ClassRoutineId { get; set; }
        public long ClassSubjectId { get; set; }
        public int SubjectTeacherId { get; set; }
        public byte ClassDayId { get; set; }
        public long ClassPeriodId { get; set; }
        public byte? Status { get; set; }
    }
    public class EntireClassInClassRoutineDetailsViewModel: EntireClassInClassRoutineViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ClassName { get; set; }
        public string ClassSubjectName { get; set; }
        public string SubjectTeacherName { get; set; }
        public string ClassDayName { get; set; }
        public string ClassPeriodName { get; set; }
        public int? PeriodSequence { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
    }
}
