using Common.Models;

namespace Common.EntityModels
{
    public partial class DiningMealAttendance : BaseModel
    {
        public string DiningMealAttendanceNo { get; set; }
        public DateTime MealDate { get; set; }
        public string BoarderWithTakenMeal { get; set; }
        public byte Status { get; set; }
    }
}
