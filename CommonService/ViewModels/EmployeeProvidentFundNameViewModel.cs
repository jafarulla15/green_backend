using System;

namespace Common.ViewModels
{
    public class EmployeeProvidentFundNameViewModel: BaseViewModel
    {
        public string ProvidentFundNameNo { get; set; }
        public string ProvidentFundName { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class EmployeeProvidentFundNameDetailsViewModel: EmployeeProvidentFundNameViewModel
    {
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
