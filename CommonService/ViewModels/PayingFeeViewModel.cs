using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class PayingFeeViewModel
    {
        public long StudentId { get; set; }
        public decimal Amount { get; set; }
        public byte FeeId { get; set; }
    }
    public class PayingFees
    {
        public long StudentId { get; set; }
        public decimal Amount { get; set; }
        public long FeeId { get; set; }
        public string FeeName { get; set; }
        public decimal DueAmount { get; set; }
        public decimal Payable { get; set; }
    }
}
