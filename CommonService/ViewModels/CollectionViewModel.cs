namespace Common.ViewModels
{
    public class InventoryCollectionDetailsViewModel : InventoryCollectionViewModel
    {        
        public string CollectionMode { get; set; }
        public string CollectionDateString { get; set; }
        public string CustomerTypeName { get; set; }
        public string StatusName { get; set; }
    }
    public class DebtorDetailsViewModel
    {
        public long Id { get; set; }
        public string DebtorNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public decimal? TotalPayble { get; set; }
        public decimal? PayAmount { get; set; }
    }
}
