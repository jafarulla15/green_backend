using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExamName : BaseModel
    {
        public string ExamNameNo { get; set; }
        public string Name { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public ExamSetting ExamSetting { get; set; }

    }
}
