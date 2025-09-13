using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DiningMealViewModel: BaseViewModel
    {
        public string MealNo { get; set; }
        public string MealName { get; set; }
        public byte DiningMealNumberId { get; set; }
        public int MealSequence { get; set; }
        public string MealKey { get; set; }
        public decimal MealSize { get; set; }
        public TimeSpan MealTime { get; set; }
        public decimal? MealRate { get; set; }
        public bool IsChecked { get; set; }
    }
    public class DiningMealDetailsViewModel : DiningMealViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string DiningMealNumberString { get; set; }
        public bool? IsPrevent { get; set; }
        public string StatusName { get; set; }
        public int? MealNumber { get; set; }
        public string MealTimeString { get; set; }
    }
}
