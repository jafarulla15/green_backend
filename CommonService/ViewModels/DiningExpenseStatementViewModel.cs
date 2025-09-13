using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DiningExpenseStatementViewModel
    {
        public string DateString { get; set; }
        public string TransactionId { get; set; }
        public DateTime Date { get; set; }
        public bool IsStockProduct { get; set; }
        public string ProductName { get; set; }
        public decimal Rate { get; set; }
        public decimal Qty { get; set; }
        public decimal Amount { get; set; }
        public string ProductTypeName { get; set; }
        public string Unit { get; set; }
    }
}
