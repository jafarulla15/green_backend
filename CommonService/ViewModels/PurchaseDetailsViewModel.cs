using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class PurchaseDetailsViewModel
    {
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        //public int? PurchasePriceId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? ItemDiscount { get; set; }
        public decimal? ItemVat { get; set; }
    }
    public class PurchaseDetailsTableDataViewModel : PurchaseDetailsViewModel
    {
        public string ProductItemNo { get; set; }
        public string ProductName { get; set; }
        public string QtyWithUnit { get; set; }
    }
}
