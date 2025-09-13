using System;
using System.Collections.Generic;
using System.Text;

namespace Common.EntityModels
{
    public class SyndicateElectionResult
    {
        public string SyndicateElectionResultNo { get; set; }
        public long? SyndicateElectionId { get; set; }
        public long TotalVoter { get; set; }
        public long TotalCastingVote { get; set; }
        public long TotalVoidVote { get; set; }
        public string Result { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? SubmittedBy { get; set; }
        public DateTime? SubmitedDate { get; set; }
        public long? CancelledBy { get; set; }
        public DateTime? CancelledDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? TerminatedBy { get; set; }
        public DateTime? TerminateDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public long? SuspendedBy { get; set; }
        public DateTime? SuspendedDate { get; set; }
        public byte Status { get; set; }
    }
    //public class SyndicateElectionResultDetailsViewModel
    //{
    //    public long SyndicateNominationApplicationId { get; set; }
    //    public long TotalCastingVote { get; set; }
    //    public byte Status { get; set; }
    //}
}
