using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeAcquiredLeaveNameViewModel: BaseViewModel
    {
        public string AcquiredLeaveNameNo { get; set; }
        public string Name { get; set; }
        public string Sequence { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class EmployeeAcquiredLeaveNameDetailsViewModel : EmployeeAcquiredLeaveNameViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
