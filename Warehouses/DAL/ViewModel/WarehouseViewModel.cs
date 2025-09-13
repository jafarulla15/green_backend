namespace Common.ViewModels
{
    public class WarehouseViewModel : BaseViewModel
    {
        public string WarehouseNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public bool? IsDefault { get; set; }
    }
    public class WarehouseDetailsViewModel : WarehouseViewModel
    {
        public bool? IsDeletable { get; set; }
        public string IsDefaultString { get; set; }
        public string StatusName { get; set; }
    }
}

