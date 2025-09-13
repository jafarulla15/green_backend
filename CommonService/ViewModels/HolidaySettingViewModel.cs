using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class HolidaySettingViewModel: BaseViewModel
    {
        public string HolidaySettingNo { get; set; }
        public long AcademicYearId { get; set; }
        public int[] ApplicableFor { get; set; }
        public byte DayTypeId { get; set; }
        public int HolidayNameId { get; set; }
        public DateTime? LeaveFromDate { get; set; }
        public DateTime? LeaveToDate { get; set; }
        public string Color { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public List<WeekenedDays> WeekenedDays { get; set; }
    }
    public class WeekenedDays
    {
        public int Keys { get; set; }
        public bool IsChecked { get; set; }
    }
    public class HolidaySettingDetailsViewModel : HolidaySettingViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string DayTypeName { get; set; }
        public string HolidayName { get; set; }
        public string LeaveFromDateString { get; set; }
        public string LeaveToDateString { get; set; }
        public string YearFromDateString { get; set; }
        public string YearToDateString { get; set; }
        public double HolidayCount { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string AcademicYearName { get; set; }
        public bool IsDeletable { get; set; }
        public List<WeekendViewModel> WeekendViewModels { get; set; }
    }
    public class WeekendViewModel
    {
        public string DayName { get; set; }
        public string DateString { get; set; }
    }
}
