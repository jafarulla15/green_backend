using Common.Models;

namespace Common.EntityModels
{
    public partial class InternalTransfer : BaseModel
    {
        public string InternalTransferNo { get; set; }
        public DateTime TransferDate { get; set; }
        public long? SentBy { get; set; }
        public long SentTo { get; set; }
        public DateTime? SentDate { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
