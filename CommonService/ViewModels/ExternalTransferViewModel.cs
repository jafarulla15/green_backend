using System;

namespace Common.ViewModels
{
    public class ExternalTransferViewModel : BaseViewModel
    {
        public string ExternalTransferNo { get; set; }
        public long? RequestBy { get; set; }
        public DateTime? RequestDate { get; set; }
        public long ExternalPersonId { get; set; }
        public byte ExternalTypeId { get; set; }
        public string Note { get; set; }
        public decimal? Received { get; set; }
        public decimal? Paid { get; set; }
        public DateTime TransferDate { get; set; }
        public decimal? Balance { get; set; }
        public string PaymentDocument { get; set; }
        public string PaymentDocumentName { get; set; }
        public byte? TransferFrom { get; set; }
        public long CapturedBy { get; set; }
        public bool IsFormVoucher { get; set; } = false;
        public string File { get; set; }
        public string FileName { get; set; }
    }
    public class ExternalTransferDetailsViewModel : ExternalTransferViewModel
    {
        public string TransferDateString { get; set; }
        public string ExternalPersonName { get; set; }
        public string ExternalTypeName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string FromToUser { get; set; }
        public bool IsReceived { get; set; }
        public bool IsSent { get; set; }
        public bool OnAction { get; set; }
        public string PaymentDocumentView { get; set; }
    }
    public class StatementViewModel
    {
        public string TransactionId { get; set; }
        public DateTime Date { get; set; }
        public string DateString { get; set; }
        public decimal? Recieve { get; set; }
        public decimal? Paid { get; set; }
        public decimal? Balance { get; set; }
        public string Description { get; set; }
    }
}
