using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class EmployeeType : BaseModel
    {
        public string EmployeeTypeNo { get; set; }
        public string Name { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public Designation Designation { get; set; }
    }
}
