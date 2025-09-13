using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeAllowancePayable : BaseModel
    {
        public string EmployeeAllowancePayableNo { get; set; }
        public long EmployeeId { get; set; }
        public long AllowanceSettingId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ApplicableFor { get; set; }
        public DateTime AppliedDate { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeSalaryAllowancePayment EmployeeSalaryAllowancePayment { get; set; }
    }
}
