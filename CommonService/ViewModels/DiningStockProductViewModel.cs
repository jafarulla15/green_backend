using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DiningStockProductViewModel: BaseViewModel
    {
        public string ProductNo { get; set; }
        public string ProductName { get; set; }
        public string AttributeAndValue { get; set; }
        public string Brand { get; set; }
        public byte StockProductType { get; set; }
        public string Unit { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class DiningStockProductDetailsViewModel : DiningStockProductViewModel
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
