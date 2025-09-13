using Common.Models;

namespace Common.EntityModels
{
    public partial class MerpPayment : PrimaryKeyModel
    {
        public long MerpUserId { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int? TransactionTypeId { get; set; }
        public string TransactionNo { get; set; }
    }
}
