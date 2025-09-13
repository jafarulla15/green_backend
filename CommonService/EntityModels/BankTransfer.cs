using Common.Models;

namespace Common.EntityModels
{
    public partial class BankTransfer : BaseModel
    {
        public string BankTransferNo { get; set; }
        public long BankAccountId { get; set; }
        public decimal? Deposit { get; set; }
        public decimal? Withdraw { get; set; }
        public string TransectionNo { get; set; }
        public DateTime TransectionDate { get; set; }
        public byte? TransferFromForm { get; set; }
        public string PaymentDocument { get; set; }
        public string Note { get; set; }
        public long? RequestBy { get; set; }
        public DateTime? RequestDate { get; set; }
        public byte Status { get; set; }
    }
}
