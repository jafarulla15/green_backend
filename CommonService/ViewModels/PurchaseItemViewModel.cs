using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class PurchaseItemViewModel
    {
        public long? Id { get; set; }
        public long? PurchaseId { get; set; }
        public long? ProductId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? AdditionalCost { get; set; }
        public decimal? TotalPrice { get; set; }
        public string ItemName { get; set; }
        public List<UnitViewModel> Units { get; set; }
        public long? UnitId { get; set; }
        public string UnitName { get; set; }
    }
}
