using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExternalPersonViewModel: BaseViewModel
    {
        public long? ExternalPersonId { get; set; }
        public string ExternalPersonNo { get; set; }
        public string ExternalPersonName { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string EmailNo { get; set; }
        public long RelationshipId { get; set; }
        public string Address { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool OnAction { get; set; }
        
    }
    public class ExternalPersonDetailsViewModel: ExternalPersonViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string RelationshipName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public decimal? Balance { get; set; }
    }
}
