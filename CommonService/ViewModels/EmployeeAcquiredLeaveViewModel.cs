using System;

namespace Common.ViewModels
{
    public class EmployeeAcquiredLeaveViewModel
    {
        public long? Id { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public string EmployeeAcquiredLeaveNo { get; set; }
        public int LeaveSettingId { get; set; }
        public DateTime AppliedDate { get; set; }
        public byte LeaveNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal AcquiredLeave { get; set; }
        public byte Status { get; set; }
    }
    public class EmployeeAcquiredLeaveDetailsViewModel: EmployeeAcquiredLeaveViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string AppliedDateSting { get; set; }
        public string ApplicableTypeName { get; set; }
        public string LeaveName { get; set; }
        public string EmployeeName { get; set; }
    }
}
