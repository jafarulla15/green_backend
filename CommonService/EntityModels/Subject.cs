using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class Subject : BaseModel
    {
        public string SubjectNo { get; set; }
        public string SubjectName { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public ClassSubject ClassSubject { get; set; }
        [NotMapped]
        public Employee Employee { get; set; }
    }
}
