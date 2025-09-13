namespace Common.ViewModels
{
    public class MobileBankTransferViewModel : BaseViewModel
    {
        public string MobileBankingTransferNo { get; set; }
        public long MobileBankingAccId { get; set; }
        public string TransectionNo { get; set; }
        public byte? TransferFrom { get; set; }
        public DateTime TransectionDate { get; set; }
        public string Note { get; set; }
        public long? RequestBy { get; set; }
        public DateTime? RequestDate { get; set; }
        public decimal? Deposit { get; set; }
        public decimal? Withdraw { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectReason { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public bool OnAction { get; set; }
        public bool IsFormVoucher { get; set; } = false;
    }
    public class MobileBankTransferDetailsViewModel : MobileBankTransferViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string TransferFromName { get; set; }
        public string StatusName { get; set; }
        public string FromToUser { get; set; }
        public string TransectionDateString { get; set; }
        public string RequestByName { get; set; }
        public string RequestDateString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string ForwardedByName { get; set; }
        public string ForwardedDateString { get; set; }
        public string RejectedByName { get; set; }
        public string RejectedDateString { get; set; }
        public string ApprovedByName { get; set; }
        public string ApproveDateString { get; set; }
        public bool IsSent { get; set; }
        public bool IsReceived { get; set; }
    }
    public class CreateMoblieBankTransferViewModel
    {
        public List<UserViewModel> Users { get; set; }
        public List<MobileBankTransferDetailsViewModel> MobileBankAccounts { get; set; }
        public bool Decision { get; set; }
    }
}
