using Common.Models;

namespace Common.EntityModels
{
    public partial class DiningMeal : BaseModel
    {
        public string DiningMealNo { get; set; }
        public byte DiningMealNumberId { get; set; }
        public string MealName { get; set; }
        public int MealSequence { get; set; }
        public string MealKey { get; set; }
        public decimal MealSize { get; set; }
        public TimeSpan MealTime { get; set; }
        public decimal? MealRate { get; set; }
        public byte Status { get; set; }
    }
}
