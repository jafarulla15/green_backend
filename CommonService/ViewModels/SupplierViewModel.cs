namespace Common.ViewModels
{
    public class SupplierViewModel : BaseViewModel
    {
        public string SupplierNo { get; set; }
        public bool IsIMSSupplier { get; set; }
        public string BusinessName { get; set; }
        public string OwnerName { get; set; }
        public string OwnerNumber { get; set; }
        public string OfficeNumber { get; set; }
        public string TradeLienceNo { get; set; }
        public string TINNumber { get; set; }
        public string Address { get; set; }
        public string WebAddress { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactNumber { get; set; }
    }
    public class SupplierDetailsViewModel : SupplierViewModel
    {
        public string StatusName { get; set; }
        public string CreatedDateString { get; set; }
        public string ModifiedByName { get; set; }
        public string ModifiedDateString { get; set; }
    }
    public class UserSupplierViewModel : SupplierViewModel
    {
        public string ProfilePicture { get; set; }
        public string Password { get; set; }
        //public MobileNumberModel CusMobile { get; set; }
        public AddressModel CusAddress { get; set; }
        public string FileName { get; set; }
    }
}
