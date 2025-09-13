using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DiningStockManageViewModel: BaseViewModel
    {
        public string StockNo { get; set; }
        public DateTime StockForMonth { get; set; }
        public long StockProductId { get; set; }
        public decimal StockQty { get; set; }
        public decimal Rate { get; set; }
        public decimal Price { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class DiningStockManageDetailsViewModel : DiningStockManageViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ProductName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
    }
    public class DiningStockManageAddDataViewModel: DiningStockManageDetailsViewModel
    {
        public decimal UsedQyt { get; set; }
        public decimal InStock { get; set; }
        public string Unit { get; set; }
    }
}
