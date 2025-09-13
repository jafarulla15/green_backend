using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DiningStockAdjustmentViewModel: BaseViewModel
    {
        public string AdjustmentNo { get; set; }
        public DateTime AdjustmentForMonth { get; set; }
        public long ProductId { get; set; }
        public decimal RemainingQty { get; set; }
        public decimal Rate { get; set; }
        public decimal Price { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class DiningStockAdjustmentTableDataViewModel: DiningStockAdjustmentViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string Month { get; set; }
        public int NoOfAdjustmentProduct { get; set; }
        public int Key { get; set; }
    }
    public class DiningStockAdjustmentDetailsViewModel : DiningStockAdjustmentTableDataViewModel
    {
        public decimal UsedQty { get; set; }
        public decimal UsedItemPrice { get; set; }
        public string ProductName { get; set; }
        public string Unit { get; set; }
        public string AdjustmentForMonthString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
    }
    public class DiningStockAdjustmentAddDataViewModel : DiningStockAdjustmentViewModel
    {
        public long DiningStockAdjustmentId { get; set; }
        public decimal TotalQty { get; set; }
        public decimal UsedQyt { get; set; }
        public string UsedQytString { get; set; }
        public string RemainingQtyString { get; set; }
        public decimal InStock { get; set; }
        public string Unit { get; set; }
        public string ProductName { get; set; }
    }
}
