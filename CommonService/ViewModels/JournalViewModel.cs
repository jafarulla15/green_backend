using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class JournalViewModel
    {
        //public object Id { get; set; }
        public string JournalNo { get; set; }
        public DateTime Date { get; set; }
        public string DateString { get; set; }
        public string Description { get; set; }
        public decimal Receivable { get; set; }
        public decimal Payable { get; set; }
        public decimal Received { get; set; }
        public decimal Paid { get; set; }
    }
}
