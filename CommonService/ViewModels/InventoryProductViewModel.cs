using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InventoryProductViewModel : BaseViewModel
    {
        public string InventoryProductNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long CategoryId { get; set; }
        public string Unit { get; set; }
        public bool IsIntegerUnit { get; set; }
    }
    public class InventoryProductDetailsViewModel : InventoryProductViewModel
    {
        public bool IsDeletable { get; set; }
        public string CategoryName { get; set; }
        public string StatusName { get; set; }
    }
}
