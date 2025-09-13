using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class TransportationViewModel
    {
        public long? Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public string TansportationNo { get; set; }
        public long? SalesId { get; set; }
        public long? PurchaseId { get; set; }
        public long? VehicleId { get; set; }
        public long? DriverId { get; set; }
        public decimal TransportCostAmount { get; set; }
        public byte Status { get; set; }
    }
}
