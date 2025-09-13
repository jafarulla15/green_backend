using System;

namespace Common.ViewModels
{
    public class StudentLeaveApplicationViewModel : BaseViewModel
    {
        public string StudentLeaveApplicationNo { get; set; }
        public DateTime? ApplicationDate { get; set; }
        public DateTime AppliedFromDate { get; set; }
        public DateTime AppliedToDate { get; set; }
        public long AppliedTo { get; set; }
        public long StudentId { get; set; }
        public string LeaveSubject { get; set; }
        public DateTime? ApprovedForm { get; set; }
        public DateTime? ApprovedTo { get; set; }
        public string Note { get; set; }
        public string ClassId { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class StudentLeaveApplicationDetailsViewModel: StudentLeaveApplicationViewModel
    {
        public bool IsApprovalPower { get; set; }
        public string ClassName { get; set; }
        public string StudentName { get; set; }
        public string ClassRoll { get; set; }
        public string InstituteName { get; set; }
        public string InstituteAddress { get; set; }
        public string ApplicationDateString { get; set; }
        public string AppliedToName { get; set; }
        public string AppliedFromDateString { get; set; }
        public string AppliedToDateString { get; set; }
        public string ApprovedFromString { get; set; }
        public string ApprovedToString { get; set; }
        public string StatusName { get; set; }       
        public string ActionHistory { get; set; }
        public bool IsDeletable { get; set; }
        public long CreatedBy { get; set; }
        public long?[] Actions { get; set; }
    }
    public class ClassSettingAddDataModel
    {
        public long Id { get; set; }
        public string ClassSettingName { get; set; }
    }
}
