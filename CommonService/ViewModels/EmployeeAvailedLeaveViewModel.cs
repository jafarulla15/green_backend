using System;

namespace Common.ViewModels
{
    public class EmployeeAvailedLeaveViewModel: BaseViewModel
    {
        public string EmployeeAvailedLeaveNo { get; set; }
        public long AcquiredLeaveNameId { get; set; }
        public long EmployeeId { get; set; }
        public DateTime AvailedFrom { get; set; }
        public DateTime AvailedTo { get; set; }
        public DateTime? AppliedDate { get; set; }
        public string Note { get; set; }
        public string Application { get; set; }
        public long CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
    public class EmployeeAvailedLeaveDetailsViewModel : EmployeeAvailedLeaveViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string AcquiredLeaveName { get; set; }
        public string EmployeeName { get; set; }
        public string AvailedFromString { get; set; }
        public string AvailedToString { get; set; }
        public string AppliedDateString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string ForwardedByName { get; set; }
        public string ForwardedDateString { get; set; }
        public string ApprovedByName { get; set; }
        public string ApprovedDateString { get; set; }
    }
}
