using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeAllowanceSettingDetails : PrimaryKeyModel
    {
        public long AllowanceSettingId { get; set; }
        public long EmployeeId { get; set; }
        public byte Status { get; set; }
    }
}
