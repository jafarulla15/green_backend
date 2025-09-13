using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ClassPeriodViewModel: BaseViewModel
    {
        public string PeriodName { get; set; }
        public byte PeriodSequence { get; set; }
        public string ClassPeriodNo { get; set; }
        public long ShiftId { get; set; }
        public string PeriodKey { get; set; }
        public TimeSpan PeriodFromTime { get; set; }
        public TimeSpan PeriodEndTime { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class ClassPeriodDetailsViewModel : ClassPeriodViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ShiftName { get; set; }
        public string PeriodFromTimeString { get; set; }
        public string PeriodEndTimeString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string ModifiedByName { get; set; }
        public string ModifiedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
