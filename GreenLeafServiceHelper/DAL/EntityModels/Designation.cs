using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class Designation : BaseModel
    {
        public string DesignationNo { get; set; }
        public string DesignationName { get; set; }
        public long EmployeeTypeId { get; set; }
        public byte PayScaleGrade { get; set; }
        public byte Status { get; set; }

        //[NotMapped]
        //public Employee Employee { get; set; }
        //[NotMapped]
        //public ExaminerDetails ExaminerDetails { get; set; }
    }
}
