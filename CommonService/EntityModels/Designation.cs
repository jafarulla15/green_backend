using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class Designation : BaseModel
    {
        public string DesignationNo { get; set; }
        public string DesignationName { get; set; }
        public long EmployeeTypeId { get; set; }
        public byte PayScaleGrade { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public Employee Employee { get; set; }
    }
}
