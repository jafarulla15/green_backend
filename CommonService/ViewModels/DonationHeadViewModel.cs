using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DonationHeadViewModel: BaseViewModel
    {
        public string DonationHeadNo { get; set; }
        public long? DonationParentId { get; set; }
        public string DonationHeadName { get; set; }
        public byte DonationTypeId { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CaptureDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class DonationHeadDetailsViewModel: DonationHeadViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string HeadNameWithChild { get; set; }
        public string CapturedByName { get; set; }
        public string CaptureDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string DonationParentName { get; set; }
        public string DonationTypeName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
