using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class SalesItemDetailsViewModel
    {
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Price { get; set; }
        public decimal? ItemDiscount { get; set; }
        public decimal? ItemVat { get; set; }
    }
}
