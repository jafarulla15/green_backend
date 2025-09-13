using Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.EntityModels
{
    public class SalesReturnItem : PrimaryKeyModel
    {
        public long SalesReturnId { get; set; }
        public long ProductItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal? VatAmount { get; set; }
        public decimal? AdditionalCost { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
