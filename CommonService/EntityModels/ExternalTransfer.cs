using Common.Models;

namespace Common.EntityModels
{
    public partial class ExternalTransfer : BaseModel
    {
        public string ExternalTransferNo { get; set; }
        public long ExternalPersonId { get; set; }
        public byte ExternalTypeId { get; set; }
        public string Note { get; set; }
        public decimal? Received { get; set; }
        public decimal? Paid { get; set; }
        public string PaymentDocument { get; set; }
        public DateTime TransferDate { get; set; }
        public byte? TransferFrom { get; set; }
        public byte Status { get; set; }
    }
}
