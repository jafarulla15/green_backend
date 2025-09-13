using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class Subject : BaseModel
    {
        public string SubjectNo { get; set; }
        public string SubjectName { get; set; }
        public byte Status { get; set; }

        //[NotMapped]
        //public ClassSubject ClassSubject { get; set; }
        //[NotMapped]
        //public Employee Employee { get; set; }
        //[NotMapped]
        //public ExaminerDetails ExaminerDetails { get; set; }
    }
}
