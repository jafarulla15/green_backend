using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ClassSetting : BaseModel
    {
        public string ClassSettingNo { get; set; }
        public byte ClassLevelId { get; set; }
        public long ClassGroupId { get; set; }
        public long ClassNameId { get; set; }
        public string ClassKey { get; set; }
        public int Sequence { get; set; }
        public bool Admissible { get; set; }
        public bool IsPrevEduQual { get; set; }
        public string EducationBoardId { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public List<long?> ObjEducationBoardId
        {
            get
            {
                if (EducationBoardId != null)
                {
                    return JsonConvert.DeserializeObject<List<long?>>(EducationBoardId);
                }
                else
                    return new List<long?>();
            }
            set => EducationBoardId = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public ClassRoutineDetails ClassRoutineDetails { get; set; }
        [NotMapped]
        public ClassSubject ClassSubject { get; set; }
        [NotMapped]
        public ExamineSettingDetails ExamineSettingDetails { get; set; }
        [NotMapped]
        public ExamSetting ExamSetting { get; set; }
        [NotMapped]
        public DonationCandidate DonationCandidate { get; set; }
        [NotMapped]
        public FeeCollection FeeCollection { get; set; }
        [NotMapped]
        public Student Student { get; set; }

    }
}
