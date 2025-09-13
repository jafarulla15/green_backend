using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class Syllabus : BaseModel
    {
        public string SyllabusNo { get; set; }
        public long ClassSettingId { get; set; }
        public long ClassSubjectId { get; set; }
        public long ValidFromAcademicYearId { get; set; }
        public long ValidToAcademicYearId { get; set; }
        public string SyllabusDescription { get; set; }
        public string TextBookRecommandation { get; set; }
        public string CourseDuration { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<SyllabusDescriptionModel> SyllabusDescriptions
        {
            get
            {
                if (SyllabusDescription != null)
                    return JsonConvert.DeserializeObject<List<SyllabusDescriptionModel>>(SyllabusDescription);
                else
                    return new List<SyllabusDescriptionModel>();
            }
            set => SyllabusDescription = JsonConvert.SerializeObject(value);
        }
        [NotMapped]
        public List<BookRecommandationModel> BookRecommandations
        {
            get
            {
                if (TextBookRecommandation != null)
                    return JsonConvert.DeserializeObject<List<BookRecommandationModel>>(TextBookRecommandation);
                else
                    return new List<BookRecommandationModel>();
            }
            set => TextBookRecommandation = JsonConvert.SerializeObject(value);
        }
    }
}
