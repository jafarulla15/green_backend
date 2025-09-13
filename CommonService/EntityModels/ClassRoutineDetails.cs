using Common.Models;

namespace Common.EntityModels
{
    public partial class ClassRoutineDetails : PrimaryKeyModel
    {
        public long ClassRoutineId { get; set; }
        public long ClassSettingId { get; set; }
        public long ClassSubjectId { get; set; }
        public long SubjectTeacherId { get; set; }
        public byte ClassDayId { get; set; }
        public long ClassPeriodId { get; set; }
    }
}
