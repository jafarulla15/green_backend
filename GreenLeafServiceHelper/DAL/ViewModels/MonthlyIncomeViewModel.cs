using System;

namespace GreenLeafServiceHelper.ViewModels
{
    public class MonthlyIncomeViewModel: BaseViewModel
    {
        public string MonthlyIncomeNo { get; set; }
        public decimal IncomeFromRange { get; set; }
        public decimal IncomeToRange { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class MonthlyIncomeDetailsViewModel : MonthlyIncomeViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
