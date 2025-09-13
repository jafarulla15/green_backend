using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeAllowanceSetting : BaseModel
    {
        public string EmployeeAllowanceSettingNo { get; set; }
        public long AllowanceNameId { get; set; }
        //add property korton joggo
        //public bool IdCuttable { get; set; }
        //public decimal? CuttablePercent { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeAllowancePayable EmployeeAllowancePayable { get; set; }
        //[NotMapped]
        //public EmployeeSalaryAllowancePaymentDetails EmployeeSalaryAllowancePaymentDetails { get; set; }
    }
}
