using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ClassSubject : BaseModel
    {
        public string ClassSubjectNo { get; set; }
        public long SubjectId { get; set; }
        public long ClassSettingId { get; set; }
        public string SubjectCode { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public ClassRoutineDetails ClassRoutineDetails { get; set; }
        [NotMapped]
        public ExamineSettingDetails ExamineSettingDetails { get; set; }
        [NotMapped]
        public ExamSettingDetails ExamSettingDetails { get; set; }
        [NotMapped]
        [JsonData("true:ExamApplicable:ApplicableDetails", "true:ExamineSetting:SettingDetails:classSubjectId")]
        public long RefIdInJson { get; set; }
    }
}
