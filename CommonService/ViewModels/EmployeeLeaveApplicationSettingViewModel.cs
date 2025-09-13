using System;

namespace Common.ViewModels
{
    public class EmployeeLeaveApplicationSettingViewModel: BaseViewModel
    {
        public string EmployeeLeaveApplicationSettingNo { get; set; }
        public string ClassGroupId { get; set; }
        public long EmployeeId { get; set; }
    }
    public class EmployeeLeaveApplicationSettingDetailsViewModel : EmployeeLeaveApplicationSettingViewModel
    {
        public string ClassGroupName { get; set; }
        public string EmployeeName { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
