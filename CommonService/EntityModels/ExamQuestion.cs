using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class ExamQuestion : BaseModel
    {
        public string ExamQuestionNo { get; set; }
        public long ExamApplicableId { get; set; }
        //for filter data in list
        public long AcademicYearId { get; set; }
        public long ClassSubjectId { get; set; }
        public string Question { get; set; }
        public string ModeratedBy { get; set; }
        public string ModeratedDate { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<long?> Moderators
        {
            get
            {
                if (ModeratedBy != null)
                    return JsonConvert.DeserializeObject<List<long?>>(ModeratedBy);
                else
                    return new List<long?>();
            }
            set => ModeratedBy = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<DateTime?> ModeratedDates
        {
            get
            {
                if (ModeratedDate != null)
                    return JsonConvert.DeserializeObject<List<DateTime?>>(ModeratedDate);
                else
                    return new List<DateTime?>();
            }
            set => ModeratedDate = JsonConvert.SerializeObject(value);
        }
    }
}
