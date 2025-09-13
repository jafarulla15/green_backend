using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeEduQual : PrimaryKeyModel
    {
        public long EmployeeId { get; set; }
        public string ExamName { get; set; }
        public string RegistrationNo { get; set; }
        public string RollNo { get; set; }
        public string BordorUniversity { get; set; }
        public string SubjectName { get; set; }
        public string PassingYear { get; set; }
        public byte Result { get; set; }
        public byte? Gpascale { get; set; }
        public string ResultCgpa { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
    }
}
