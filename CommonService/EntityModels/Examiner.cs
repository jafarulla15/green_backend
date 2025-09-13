using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class Examiner : BaseModel
    {
        public string ExaminerNo { get; set; }
        //public bool IsInternalExaminer { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string Name { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public ExamineSettingDetails ExamineSettingDetails { get; set; }
    }
}
