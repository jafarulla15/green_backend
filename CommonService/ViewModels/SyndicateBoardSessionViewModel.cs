using System;

namespace Common.ViewModels
{
    public class SyndicateBoardSessionViewModel : BaseViewModel
    {
        public string SyndicateBoardSessionNo { get; set; }
        public string SessionName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class SyndicateBoardSessionDetailsViewModel : SyndicateBoardSessionViewModel
    {
        public string StartDateString { get; set; }
        public string EndDateString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
