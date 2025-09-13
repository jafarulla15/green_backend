using Common.Models;

namespace Common.EntityModels
{
    public class PaymentInstallment : BaseModel
    {
        public string PaymentInstallmentNo { get; set; }
        public byte ClientTypeId { get; set; }
        public long ClientId { get; set; }
        public string ClientName { get; set; }
        public string PayableId { get; set; }
        public decimal TotalPayble { get; set; }
        public string Installment { get; set; }
        public byte Status { get; set; }
    }
}
