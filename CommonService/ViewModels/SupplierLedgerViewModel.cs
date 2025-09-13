using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class SupplierLedgerViewModel
    {
        public long? PersonId { get; set; }
        public string SupplierNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public decimal? Balance { get; set; }
        public byte Status { get; set; }
        public string StatusName { get; set; }
    }
}
