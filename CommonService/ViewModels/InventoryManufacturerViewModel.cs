using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class InventoryManufacturerViewModel: BaseViewModel
    {
        public string InventoryManufacturerNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class InventoryManufacturerDetailsViewModel : InventoryManufacturerViewModel
    {
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
