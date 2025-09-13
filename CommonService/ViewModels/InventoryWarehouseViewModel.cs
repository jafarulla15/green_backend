using System;
namespace Common.ViewModels
{
    public class InventoryWarehouseViewModel: BaseViewModel
    {
        public string InventoryWarehouseNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public bool IsDefault { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class InventoryWarehouseDetailsViewModel : InventoryWarehouseViewModel
    {
        public string IsDefaultString { get; set; }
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
