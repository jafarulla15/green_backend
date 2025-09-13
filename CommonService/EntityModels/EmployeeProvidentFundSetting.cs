using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeProvidentFundSetting : BaseModel
    {
        public string EmployeeProvidentFundSettingNo { get; set; }
        public long ProvidentFundNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public bool IsBasicSalary { get; set; }
        public decimal SalaryRangeFrom { get; set; }
        public decimal SalaryRangeTo { get; set; }
        public bool IsPercentage { get; set; }
        public decimal EmployeeAmount { get; set; }
        public decimal InstituteAmount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeProvidentFund EmployeeProvidentFund { get; set; }
    }
}
