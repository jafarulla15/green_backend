using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InternalTransferViewModel: BaseViewModel
    {
        public string InternalTransferNo { get; set; }
        public long? SentBy { get; set; }
        public long SentTo { get; set; }
        public DateTime? SentDate { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public string RejectReason { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdateDate { get; set; }
        public long? CanceledBy { get; set; }
        public DateTime? CanceledDate { get; set; }
        public DateTime TransferDate { get; set; }
    }
    public class InternalTransferTableViewModel : InternalTransferViewModel
    {
        public string SentDateString { get; set; }
        public string SentByName { get; set; }
        public string SentToName { get; set; }
        public string ApprovedByName { get; set; }
        public string ApproveDateString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdateDateString { get; set; }
        public string TransferDateString { get; set; }
        public string StatusName { get; set; }
        public string FromToUser { get; set; }
        public decimal Received { get; set; }
        public decimal Sent { get; set; }
        public bool IsReceived { get; set; }
        public bool IsSent { get; set; }
    }
}
