using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InventorySalesViewModel: BaseViewModel
    {
        public string InventorySalesNo { get; set; }
        public DateTime SalesDate { get; set; }
        public int ItemQty { get; set; }
        public decimal ItemTotal { get; set; }
        public decimal? VATAmount { get; set; }
        //Below 3 items should transfer to a json or a table named AdditionalBill
        public decimal? TransportCost { get; set; }
        public decimal? LaborCost { get; set; }
        public decimal? OthersCost { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal TotalBill { get; set; }
        public byte SalesModeId { get; set; }
        public long CustomerId { get; set; }
        public byte CustomerTypeId { get; set; }
        //it should go to salesItem.
        public long? WarehouseId { get; set; }
        //public long? CounterId { get; set; }
        public string Note { get; set; }
        public List<SalesItemViewModel> SalesItems { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public string Instrument { get; set; }
        public byte? CollectionModeId { get; set; }
    }
    public class InventorySalesTableViewModel: InventorySalesViewModel
    {
        public string SalesDateString { get; set; }
        public string CustomerName { get; set; }
        public string ResponsibleEmpName { get; set; }
        public decimal Total { get; set; }
        public string StatusName { get; set; }
        public string CustomerTypeName { get; set; }
        public string SalesModeName { get; set; }
    }
}
