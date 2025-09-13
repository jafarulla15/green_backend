using Common.Models;

namespace Common.EntityModels
{
    public partial class ExamineSetting : BaseModel
    {
        public string ExamineSettingNo { get; set; }
        public long ApplicableExamId { get; set; }
        //for filter data in list
        public long AcademicYearId { get; set; }
        public string SettingDetails { get; set; }
        public byte Status { get; set; }
    }
}
