using System;

namespace Common.ViewModels
{
    public class ServiceProviderViewModel: BaseViewModel
    {
        public string ServiceProviderNo { get; set; }
        public string ServiceProviderName { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string EmailNo { get; set; }
        public string BusinessInformation { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class ServiceProviderDetailsViewModel : ServiceProviderViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
