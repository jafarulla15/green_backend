using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class ExamSchedule : BaseModel
    {
        public string ExamScheduleNo { get; set; }
        public long ApplicableExamId { get; set; }
        public string ExamScheduleDetails { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<ExamScheduleDetailsModel> ObjExamScheduleDetails
        {
            get
            {
                if (ExamScheduleDetails != null)
                    return JsonConvert.DeserializeObject<List<ExamScheduleDetailsModel>>(ExamScheduleDetails);
                else
                    return new List<ExamScheduleDetailsModel>();
            }
            set => ExamScheduleDetails = JsonConvert.SerializeObject(value);
        }
    }
}
