using System;
using System.Collections.Generic;
using System.Text;

namespace UserIdentityServer.Models
{
    public class ActionHistory
    {
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? SavedBy { get; set; }
        public DateTime? SavedDate { get; set; }
        public long? SubmittedBy { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public long? RequestedBy { get; set; }
        public DateTime? RequestedDate { get; set; }
        public long? CancelledBy { get; set; }
        public DateTime? CancelledDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? AuditedBy { get; set; }
        public DateTime? AuditedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? AppliedBy { get; set; }
        public DateTime? AppliedDate { get; set; }
        public long? PublishedBy { get; set; }
        public DateTime? PublishedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectReason { get; set; }
        public long? ClosedBy { get; set; }
        public DateTime? ClosedDate { get; set; }
        public long? StudentBy { get; set; }
        public DateTime? StudentDate { get; set; }
        public long? ImportedBy { get; set; }
        public DateTime? ImportedDate { get; set; }
        public long? ExpelledBy { get; set; }
        public DateTime? ExpelledDate { get; set; }
        public long? TerminatedBy { get; set; }
        public DateTime? TerminatedDate { get; set; }
        public long? SuspendedBy { get; set; }
        public DateTime? SuspendedDate { get; set; }
        public string TerminatedReason { get; set; }
        public long? TransferedBy { get; set; }
        public DateTime? TransferedDate { get; set; }
        public long? ActivedBy { get; set; }
        public DateTime? ActivedDate { get; set; }
        public long? InactivedBy { get; set; }
        public DateTime? InactivedDate { get; set; }
        public long? CalledBy { get; set; }
        public DateTime? CalledDate { get; set; }
        public long? OrderedBy { get; set; }
        public DateTime? OrderedDate { get; set; }
        public long? PurchasedBy { get; set; }
        public DateTime? PurchasedDate { get; set; }
        public long? DeliveredBy { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public long? SoldBy { get; set; }
        public DateTime? SoldDate { get; set; }
        public long? ConfirmedBy { get; set; }
        public DateTime? ConfirmedDate { get; set; }
    }
}
