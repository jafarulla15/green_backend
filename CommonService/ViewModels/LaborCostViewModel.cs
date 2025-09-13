using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class LaborCostViewModel
    {
        public long? Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public string LaborCostNo { get; set; }
        public long? SalesId { get; set; }
        public long? PurchaseId { get; set; }
        public decimal? LaborCostAmount { get; set; }
        public byte Status { get; set; }
    }
}
