using Common.Models;

namespace Common.EntityModels
{
    public partial class ClassRoutine : BaseModel
    {
        public string ClassRoutineNo { get; set; }
        public long? ShiftId { get; set; }
        public long AcademicYearId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Note { get; set; }
        public long? PublishBy { get; set; }
        public DateTime? PublishDate { get; set; }
        public byte Status { get; set; }
    }
}
