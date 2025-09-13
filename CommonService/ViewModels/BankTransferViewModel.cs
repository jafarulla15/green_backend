
using Common.EntityModels;

namespace Common.ViewModels
{
    public class BankTransferViewModel : BaseViewModel
    {
        public string BTransferNo { get; set; }
        public long BankAccountId { get; set; }
        public decimal? Deposit { get; set; }
        public decimal? Withdraw { get; set; }
        public string TransectionNo { get; set; }
        public DateTime TransectionDate { get; set; }
        public byte? TransferFromForm { get; set; }
        public string PaymentDocument { get; set; }
        public string PaymentDocumentName { get; set; }
        public string Note { get; set; }
        public long? RequestBy { get; set; }
        public DateTime? RequestDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectReason { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApproveDate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? CanceledBy { get; set; }
        public DateTime? CanceledDate { get; set; }
        public bool OnAction { get; set; }
        public bool IsFormVoucher { get; set; } = false;
    }
    public class BankTransferDetailsViewModel : BankTransferViewModel
    {
        public string BankAccountNo { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string RequestByName { get; set; }
        public string RejectedByName { get; set; }
        public string ApprovedByName { get; set; }
        public string CapturedByName { get; set; }
        public string UpdatedByName { get; set; }
        public string StatusName { get; set; }
        public string FromToUser { get; set; }
        public bool IsReceived { get; set; }
        public bool IsSent { get; set; }
        public string RequestDateString { get; set; }
        public string RejectedDateString { get; set; }
        public string ApproveDateString { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedDateString { get; set; }
        public string TransectionDateString { get; set; }
    }
    public class CreateBankTransferViewModel
    {
        public List<UserViewModel> Users { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
        public bool Decision { get; set; }
    }
}
