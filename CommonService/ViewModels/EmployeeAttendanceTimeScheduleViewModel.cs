using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeAttendanceTimeScheduleViewModel : BaseViewModel
    {
        public string EmployeeAttendanceTimeScheduleNo { get; set; }
        public TimeSpan EntryTimeStart { get; set; }
        public TimeSpan OfficeTimeStart { get; set; }
        public TimeSpan LateCountStart { get; set; }
        public TimeSpan LateCountEnd { get; set; }
        public TimeSpan OutTimeStart { get; set; }
        public TimeSpan OfficeTimeEnd { get; set; }
        public TimeSpan OutTimeEnd { get; set; }
    }
    public class EmployeeAttendanceTimeScheduleDetailsViewModel : EmployeeAttendanceTimeScheduleViewModel
    {
        public string EntryTimeStartString { get; set; }
        public string OfficeTimeStartString { get; set; }
        public string LateCountStartString { get; set; }
        public string LateCountEndString { get; set; }
        public string OutTimeStartString { get; set; }
        public string OfficeTimeEndString { get; set; }
        public string OutTimeEndString { get; set; }
        public string StatusName { get; set; }
    }
}
