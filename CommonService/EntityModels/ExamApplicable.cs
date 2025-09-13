using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExamApplicable : BaseModel
    {
        public string ExamApplicableNo { get; set; }
        public long AcademicYearId { get; set; }
        public DateTime ApplicableFor { get; set; }
        public DateTime AppliedDate { get; set; }
        public long ExamSettingId { get; set; }
        public string ApplicableDetails { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<ApplicableDetails> ObjApplicableDetails
        {
            get
            {
                if (ApplicableDetails != null)
                    return JsonConvert.DeserializeObject<List<ApplicableDetails>>(ApplicableDetails);
                else
                    return new List<ApplicableDetails>();
            }
            set => ApplicableDetails = JsonConvert.SerializeObject(value, new JsonSerializerSettings
            { ContractResolver = new CamelCasePropertyNamesContractResolver() });
        }
    }
}
