using System;

namespace Common.ViewModels
{
    public class EmployeeAcquiredLeaveSettingViewModel: BaseViewModel
    {
        public string AcquiredLeaveSettingNo { get; set; }
        public byte LeaveNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal AllocatedLeave { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class EmployeeAcquiredLeaveSettingDetailsViewModel : EmployeeAcquiredLeaveSettingViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string LeaveName { get; set; }
        public string ApplicableTypeName { get; set; }
        public string ValidFromString { get; set; }
        public string ValidToString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
