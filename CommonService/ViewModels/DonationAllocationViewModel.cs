using Common.EntityModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DonationAllocationViewModel: BaseViewModel
    {
        public string AllocationNo { get; set; }
        public string AllocationNote { get; set; }
        public byte ApplicableTypeId { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime? ValidToDate { get; set; }
        public decimal Amount { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectReason { get; set; }
        public long CapturedBy { get; set; }
        public bool IsRowAction { get; set; }
        public List<DonationAllocationDetails> DonationAllocationDetails { get; set; }
    }
    public class DonationAllocationTableViewModel: DonationAllocationViewModel
    {
        public string ValidFromToDateString { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ApplicableTypeName { get; set; }
        public string ValidFromDateString { get; set; }
        public string ValidToDateString { get; set; }
        public List<DonationAllocationDetailsViewModel> AllocationDetails { get; set; }
        public bool IsDeletable { get; set; }
    }
}
