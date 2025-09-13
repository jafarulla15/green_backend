using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class SwDonationPayableDetailsViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string SwDonationPayableNo { get; set; }
        public long CandidateId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public long AllocationId { get; set; }
        public decimal Amount { get; set; }
        public DateTime AppliedDate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CaptureDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public byte Status { get; set; }
        public string CandidateName { get; set; }
        public string AppliedDateString { get; set; }
        public string StudentNo { get; set; }
        public string ClassName { get; set; }
        public string MobileNo { get; set; }
        public string ApplicableTypeName { get; set; }
        public string CandidateNo { get; set; }
    }
}
