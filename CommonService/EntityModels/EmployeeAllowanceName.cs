using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeAllowanceName : BaseModel
    {
        public string EmployeeAllowanceNameNo { get; set; }
        public string Name { get; set; }
        public string Sequence { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeAllowanceSetting EmployeeAllowanceSetting { get; set; }
    }
}
