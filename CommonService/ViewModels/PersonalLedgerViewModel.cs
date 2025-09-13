using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class PersonalLedgerViewModel
    {
        public long Id { get; set; }
        public string TransactionId { get; set; }
        public DateTime Date { get; set; }
        public string DateString { get; set; }
        public string Description { get; set; }
        public decimal Received { get; set; }
        public decimal Paid { get; set; }
        public decimal Balance { get; set; }
        public bool HasPreviousRecord { get; set; }
        public string Status { get; set; }
        public byte Type { get; set; }
    }
}
