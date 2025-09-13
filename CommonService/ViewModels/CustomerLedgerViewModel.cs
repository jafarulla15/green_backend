using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class CustomerLedgerViewModel
    {
        public long? CustomerId { get; set; }
        public byte? CustomerTypeId { get; set; }
        public string CustomerNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string StatusName { get; set; }
        public decimal? Balance { get; set; }
        public byte Status { get; set; }
    }
    public class CustomerStatement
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
