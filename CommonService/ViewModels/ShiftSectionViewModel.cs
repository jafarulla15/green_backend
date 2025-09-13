using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ShiftSectionViewModel: BaseViewModel
    {
        public string ShiftSectionNo { get; set; }
        public string ShiftSectionKey { get; set; }
        public string ShiftSectionName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class ShiftSectionDetailsViewModel: ShiftSectionViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string StartTimeString { get; set; }
        public string EndTimeString { get; set; }
        public string Validity { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string ModifiedByName { get; set; }
        public string ModifiedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
