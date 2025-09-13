using Common.EntityModels;

namespace Common.ViewModels
{
    public class ExamineSettingDetailsViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public long ExamineSettingId { get; set; }
        public long ClassNameId { get; set; }
        public long ClassSubjectId { get; set; }
        public byte ExaminerTypeId { get; set; }
        public long ExaminerId { get; set; }
        public byte Status { get; set; }
        public bool IsComplete { get; set; }
    }

    public class ExamineSettingDetailsUpdateViewModel
    {
        public ClassSubjectViewModel ClassSubject { get; set; }
        public List<ExamineSettingDetails> ExamineSettingDetails { get; set; }
        public List<ExaminerTableDataViewModel> Examiners { get; set; }

    }
}
