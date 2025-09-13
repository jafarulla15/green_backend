namespace GreenLeafServiceHelper.ViewModels
{
    public class InstruementViewModel
    {
        public string ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public DateTime? TransferDate { get; set; }
        public string AccountNo { get; set; }
        public string IsCashCheque { get; set; }
        public string AccountName { get; set; }
        public string BankName { get; set; }
        public string Branch { get; set; }
        public long? BankAccountId { get; set; }
        public long? MobileBankingAccId { get; set; }
        public string TransectionNo { get; set; }
        public DateTime? DepositDate { get; set; }
        public long? ExternalId { get; set; }
        public string Note { get; set; }
        public decimal? DeductionAmount { get; set; }
        public string ExpenseDocument { get; set; }
        public string PaymentDocument { get; set; }
        public string ExpenseDocumentName { get; set; }
        public string PaymentDocumentName { get; set; }
        public byte PaymentMode { get; set; }
    }
}
