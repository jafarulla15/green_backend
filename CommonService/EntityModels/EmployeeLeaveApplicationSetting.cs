using Common.Models;

namespace Common.EntityModels
{
    public class EmployeeLeaveApplicationSetting : BaseModel
    {
        public string EmployeeLeaveApplicationSettingNo { get; set; }
        public string ClassGroupId { get; set; }
        public long EmployeeId { get; set; }
        public byte Status { get; set; }
    }
}
