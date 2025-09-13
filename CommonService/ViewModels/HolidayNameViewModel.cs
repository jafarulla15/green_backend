using System;

namespace Common.ViewModels
{
    public class HolidayNameViewModel:BaseViewModel
    {
        public string HolidayNo { get; set; }
        public string Name { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class HolidayNameDetailsViewModel : HolidayNameViewModel
    {
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
