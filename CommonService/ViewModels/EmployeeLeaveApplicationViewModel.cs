using System;

namespace Common.ViewModels
{
    public class EmployeeLeaveApplicationViewModel : BaseViewModel
    {
        public string ApplicationNo { get; set; }
        public string AppliedReason { get; set; }
        public long AppliedTo { get; set; }
        public long LeaveNameId { get; set; }
        public long EmployeeId { get; set; }
        public DateTime AppliedFromDate { get; set; }
        public DateTime AppliedToDate { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public DateTime? RecommandFrom { get; set; }
        public DateTime? RecommandTo { get; set; }
        public DateTime? ApprovedForm { get; set; }
        public DateTime? ApprovedTo { get; set; }
        public string Note { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectReason { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class EmployeeLeaveApplicationDetailsViewModel : EmployeeLeaveApplicationViewModel
    {
        public bool IsApprovalPower { get; set; }
        public string InstituteName { get; set; }
        public string CampusAddress { get; set; }
        public string Designation { get; set; }
        public string PhoneNumber { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string LeaveName { get; set; }
        public string EmployeeName { get; set; }
        public decimal AllocatedLeave { get; set; }
        public string AppliedToName { get; set; }
        public string AppliedFromDateString { get; set; }
        public string AppliedFromToDateString { get; set; }
        public double TotalAppliedDay { get; set; }
        public decimal TotalAvailableDay { get; set; }
        public double TotalRecommandDay { get; set; }
        public string AppliedToDateString { get; set; }
        public string ApplicationDateString { get; set; }
        public string ApprovedFormToString { get; set; }
        public double TotalApprovedDay { get; set; }
        public string ApprovedFormString { get; set; }
        public string ApprovedToString { get; set; }
        public string AppliedToDesignation { get; set; }
    }
}
