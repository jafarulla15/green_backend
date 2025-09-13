using System;

namespace Common.ViewModels
{
    public class StudentLeaveApplicationSettingViewModel: BaseViewModel
    {
        public string StudentLeaveApplicationSettingNo { get; set; }
        public string ClassSettingId { get; set; }
        public long EmployeeId { get; set; }
    }
    public class StudentLeaveApplicationSettingDetailsViewModel : StudentLeaveApplicationSettingViewModel
    {
        public string ClassName { get; set; }
        public string EmployeeName { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string ActionHistory { get; set; }
        public bool IsDeletable { get; set; }
        public long CreatedBy { get; set; }
        public long?[] Actions { get; set; }
    }
}
