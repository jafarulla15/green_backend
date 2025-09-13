namespace Common.ViewModels
{
    public class InventoryCustomerViewModel : BaseViewModel
    {
        public string InventoryCustomerNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Password { get; set; }
        public AddressModel CusAddress { get; set; }
        public string ProfilePicture { get; set; }
        public string FileName { get; set; }
        public DateTime? LastTranscectionDate { get; set; }
        public string StatusName { get; set; }
    }
}
