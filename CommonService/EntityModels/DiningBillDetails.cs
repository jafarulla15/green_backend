using Common.Models;

namespace Common.EntityModels
{
    public class DiningBillDetails : PrimaryKeyModel
    {
        public long DiningBillId { get; set; }
        public long BoarderId { get; set; }
        public string MealAccounts { get; set; }
        public decimal TotalMeal { get; set; }
        public decimal TotalBill { get; set; }
    }
}
