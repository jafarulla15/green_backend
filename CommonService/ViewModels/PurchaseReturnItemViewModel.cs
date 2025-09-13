using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class PurchaseReturnItemViewModel
    {
        public long Id { get; set; }
        public long PurchaseReturnId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? AdditionalCost { get; set; }

        public string ItemName { get; set; }
        public long UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal MaxQty { get; set; }
    }
}
