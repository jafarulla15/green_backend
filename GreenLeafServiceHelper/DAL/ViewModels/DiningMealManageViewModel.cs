using System;
using System.Collections.Generic;
using System.Text;

namespace GreenLeafServiceHelper.ViewModels
{
    public class DiningMealManageViewModel: BaseViewModel
    {
        public string DiningMealManageNo { get; set; }
        public string Boarders { get; set; }
        public string Meals { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class DiningMealManageTableData: DiningMealManageViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string FromDateString { get; set; }
        public string ToDateString { get; set; }
        public int TotalBoarder { get; set; }
        public string TakenMeals { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        //public List<DiningBoarderDetailsViewModel> DiningBoarderDetails { get; set; }
    }
}
