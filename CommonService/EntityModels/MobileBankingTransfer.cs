using Common.Models;

namespace Common.EntityModels
{
    public partial class MobileBankingTransfer : BaseModel
    {
        public string MobileBankingTransferNo { get; set; }
        public long MobileBankingAccId { get; set; }
        public string TransectionNo { get; set; }
        public DateTime TransectionDate { get; set; }
        public byte? TransferFrom { get; set; }
        public decimal? Deposit { get; set; }
        public decimal? Withdraw { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
