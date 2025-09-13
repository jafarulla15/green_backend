using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ApplicationProcessViewModel
    {
        public long? DraftedBy { get; set; }
        public DateTime? DraftedDate { get; set; }
        public long? SavedBy { get; set; }
        public DateTime? SavedDate { get; set; }
        public long? SubmittedBy { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class ApplicationProcessDetailsViewModel
    {
        public string DraftedByName { get; set; }
        public string DraftedDateString { get; set; }
        public string SavedByName { get; set; }
        public string SavedDateString { get; set; }
        public string SubmittedByName { get; set; }
        public string SubmittedDateString { get; set; }
        public string ForwardedByName { get; set; }
        public string ForwardedDateString { get; set; }
        public string ApprovedByName { get; set; }
        public string ApprovedDateString { get; set; }
        public string RejectedByName { get; set; }
        public string RejectedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
    }
}
