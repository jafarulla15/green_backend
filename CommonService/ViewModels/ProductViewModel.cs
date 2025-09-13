namespace Common.ViewModels
{
    public class ProductViewModel : BaseViewModel
    {
        public string InventoryProductNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long CategoryId { get; set; }
        public string Unit { get; set; }
        public bool IsIntegerUnit { get; set; }
    }
    public class ProductDetailsViewModel : ProductViewModel
    {
        public string CategoryName { get; set; }
        public string StatusName { get; set; }
    }
}
