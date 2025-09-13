using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class VATCollectionViewModel
    {
        public long? Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public string VATCollectionNo { get; set; }
        public long SalesId { get; set; }
        public long VATId { get; set; }
        public decimal TotalVATAmount { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
