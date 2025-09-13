using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Common.ViewModels
{
    public class BoarderWithTakenMealVM
    {
        public long BoarderId { get; set; }
        public decimal M0 { get; set; }
        public decimal M1 { get; set; }
        public decimal M2 { get; set; }
        public decimal M3 { get; set; }
        public decimal M4 { get; set; }
        public decimal M5 { get; set; }
        public decimal M6 { get; set; }
        public decimal M7 { get; set; }
        public decimal M8 { get; set; }
        public decimal M9 { get; set; }
        public object this[string propertyName]
        {
            get
            {
                PropertyInfo propertyInfo = this.GetType().GetProperties().FirstOrDefault(x => x.Name == propertyName);
                if (propertyInfo != null)
                    return propertyInfo.GetValue(this);
                return 0;
            }
        }
    }
    public class MealCountVM: DiningMealViewModel
    {
        public long BoarderId { get; set; }
        public DateTime MealDate { get; set; }
        public decimal TotalMeal { get; set; }
    }
}
