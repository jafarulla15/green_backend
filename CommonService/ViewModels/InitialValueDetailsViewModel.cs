using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InitialValueDetailsViewModel
    {
        public long? Id { get; set; }
        public int InitialValueId { get; set; }
        public long PersonId { get; set; }
        public decimal? DebitAmount { get; set; }
        public decimal? CreditAmount { get; set; }
        public byte Status { get; set; }
    }
    public class InitialValueForDetailsViewModel : InitialValueDetailsViewModel
    {
        public string PersonName { get; set; }
    }
}
