using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeProvidentFund : BaseModel
    {
        public string EmployeeProvidentFundNo { get; set; }
        public long ProvidentFundSettingId { get; set; }
        //public bool IsSalaray { get; set; }
        //public long? AllowanceSettingId { get; set; }
        public long EmployeeId { get; set; }
        public decimal EmployeeAmount { get; set; }
        public decimal InstituteAmount { get; set; }
        public DateTime ApplicableDate { get; set; }
        public byte Status { get; set; }
    }
}
