using Common.Models;

namespace Common.EntityModels
{
    public partial class DiningBill : BaseModel
    {
        public string DiningBillNo { get; set; }
        public DateTime BillMonth { get; set; }
        public decimal? MealRate { get; set; }
        public DateTime? AppliedDate { get; set; }
        public byte Status { get; set; }
    }
}
