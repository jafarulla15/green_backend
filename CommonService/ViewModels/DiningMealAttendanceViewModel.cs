using Common.EntityModels;

namespace Common.ViewModels
{
    public class DiningMealAttendanceViewModel : BaseViewModel
    {
        public string DiningMealManageNo { get; set; }
        public DateTime MealDate { get; set; }
        public string BoarderWithTakenMeal { get; set; }
    }
    public class DiningMealManageDetailsViewModel : DiningMealAttendanceViewModel
    {
        public DiningMealManageDetailsViewModel()
        {
            TakenMeals = new List<TakenMeals>();
        }
        public string MealDateString { get; set; }
        public int TotalBorder { get; set; }
        public decimal? TotalMeal { get; set; }
        public List<TakenMeals> TakenMeals { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public List<DiningBoarderDetailsViewModel> BoarderDetails { get; set; }
    }
    public class TakenMeals : DiningMealViewModel
    {
        public decimal TakenMealCount { get; set; }
    }
    public class DiningMealManageAddViewModel
    {
        public string MealDateString { get; set; }
        public DateTime MealDate { get; set; }
        public List<DiningBoarderDetailsViewModel> DiningBoarders { get; set; }
        public List<DiningMeal> DiningMeals { get; set; }
    }
    public class DiningMealManageEditViewModel
    {
        public DiningMealManageEditViewModel()
        {
            BoarderWithMeals = new List<BoarderWithMeal>();
        }
        public long Id { get; set; }
        public string MealDateString { get; set; }
        public DateTime MealDate { get; set; }
        public List<DiningMealDetailsViewModel> DiningMeals { get; set; }
        public List<BoarderWithMeal> BoarderWithMeals { get; set; }
    }
    public class BoarderWithMeal
    {
        public DiningBoarderDetailsViewModel DiningBoarder { get; set; }
        public List<TakenMeal> TakenMeals { get; set; }
    }
    public class TakenMeal
    {
        public int MealSequence { get; set; }
        public int DiningMealNumberId { get; set; }
        public decimal MealSize { get; set; }
    }
}
