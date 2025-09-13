using System;

namespace Common.ViewModels
{
    public class SalesItemViewModel
    {
        public long? Id { get; set; }
        public long? SalesId { get; set; }
        public long ProductId { get; set; }
        public long? ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? AdditionalCost { get; set; }
        public decimal? TotalPrice { get; set; }

        public string ItemName { get; set; }
    }
}
