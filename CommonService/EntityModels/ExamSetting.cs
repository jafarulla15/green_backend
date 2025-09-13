using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExamSetting : BaseModel
    {
        public string ExamSettingNo { get; set; }
        public long ClassSettingId { get; set; }
        public long ExamNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public byte? ApplicableMonthId { get; set; }
        public DateTime ValidFromAcademicYear { get; set; }
        public DateTime ValidToAcademicYear { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public ExamApplicable ExamApplicable { get; set; }
    }
}
