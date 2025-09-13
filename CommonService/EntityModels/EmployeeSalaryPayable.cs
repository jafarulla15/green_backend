using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeSalaryPayable : BaseModel
    {
        public string EmployeeSalaryPayableNo { get; set; }
        public long EmployeeId { get; set; }
        public long SalarySettingId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public DateTime ApplicableFor { get; set; }
        public DateTime AppliedDate { get; set; }
        public decimal PayableAmount { get; set; }
        public byte Status { get; set; }
    }
}
