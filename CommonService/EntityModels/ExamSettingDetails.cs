using Common.Models;
using Common.ViewModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExamSettingDetails : PrimaryKeyModel
    {
        public long ExamSettingId { get; set; }
        public long ClassSubjectId { get; set; }
        public decimal FullMark { get; set; }
        public string ExamScheduleAndMark { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public ExamScheduleAndMark ObjExamScheduleAndMark
        {
            get
            {
                if (ExamScheduleAndMark != null)
                    return JsonConvert.DeserializeObject<ExamScheduleAndMark>(ExamScheduleAndMark);
                else
                    return new ExamScheduleAndMark();
            }
            set => ExamScheduleAndMark = JsonConvert.SerializeObject(value, new JsonSerializerSettings
            { ContractResolver = new CamelCasePropertyNamesContractResolver() });
        }
    }
}
