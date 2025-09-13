using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class StockViewModel
    {
        public long? ProductItemId { get; set; }
        public string StockNo { get; set; }
        public string ItemName { get; set; }
        public string UnitName { get; set; }
        public decimal Stock { get; set; }
        public byte Status { get; set; }
        public string StatusName { get; set; }
    }
    public class StockStatementViewModel
    {
        public long Id { get; set; }
        public string StockNo { get; set; }
        public DateTime Date { get; set; }
        public string DateString { get; set; }
        public string Description { get; set; }
        public decimal StockIn { get; set; }
        public decimal StockOut { get; set; }
        public decimal Balance { get; set; }
        public bool HasPreviousRecord { get; set; }
        public string Status { get; set; }
        public byte Type { get; set; }
    }
    public class StockStatementDetailsViewModel
    {
        public string ItemName { get; set; }
        public string ProductTypeName { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public decimal UnitPrice { get; set; }
        public string ManufacturerName { get; set; }
        public string BarCode { get; set; }
        public string Sku { get; set; }
        public List<StockStatementViewModel> StockStatements { get; set; }
    }
}
