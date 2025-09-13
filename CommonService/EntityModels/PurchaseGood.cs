using Common.Models;

namespace Common.EntityModels
{
    public partial class PurchaseGood : BaseModel, IVoucherBaseClass
    {
        public string PurchaseGoodNo { get; set; }
        public DateTime PurchaseDate { get; set; }
        public long ExpenseHeadId { get; set; }
        public long? VoucherId { get; set; }
        public string Note { get; set; }
        public int ItemQty { get; set; }
        public string Unit { get; set; }
        public decimal Amount { get; set; }
        public long ResponsibleId { get; set; }
        public byte Status { get; set; }
    }
}
