using Common.Models;

namespace Common.EntityModels
{
    public partial class ExamineSettingDetails : PrimaryKeyModel
    {
        public long ExamineSettingId { get; set; }
        public long ClassSettingId { get; set; }
        public long ClassSubjectId { get; set; }
        public byte ExaminerTypeId { get; set; }
        public long ExaminerId { get; set; }
        public byte Status { get; set; }
    }
}
