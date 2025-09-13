using Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.EntityModels
{
    public class SalesReturn : BaseModel
    {
        public string SalesReturnNo { get; set; }
        public long SalesId { get; set; }
        public DateTime ReturnDate { get; set; }
        public int ItemQty { get; set; }
        public decimal ItemTotal { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal? TransportCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OthersCost { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal TotalBill { get; set; }
        public byte SalesReturnModeId { get; set; }
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        public long? WarehouseId { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
