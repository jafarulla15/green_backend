using Common.EntityModels;

namespace Common.ViewModels
{
    public class PriceSettingViewModel : BaseViewModel
    {
        public string InventoryPriceSettingNo { get; set; }
        public long ProductItemId { get; set; }
        public List<PriceDetailsViewModel> PriceDetails { get; set; }
    }
    public class PriceSettingDetailsViewModel : PriceSettingViewModel
    {
        public string PriceTypeName { get; set; }
        public string ProductItemName { get; set; }
        public string StatusName { get; set; }
        public List<PriceWithPriceTypeViewModel> PriceWithPriceType { get; set; }
        public PriceSettingAddDataViewModel PriceTypes { get; set; }
        public int DefaultTypeId { get; set; }
    }
    public class PriceDetailsViewModel
    {
        public long PriceTypeId { get; set; }
        public bool? IsAvgOfLastLot { get; set; }
        public decimal PurchasePrice { get; set; }
        public bool IsPercentage { get; set; }
        public decimal SalesPrice { get; set; }
        public bool IsFixedPrice { get; set; }
    }
    public class PriceSettingAddDataViewModel
    {
        public long Id { get; set; }
        public string ItemName { get; set; }
        public List<PriceType> PriceTypes { get; set; }
        public bool HasPriceSetting { get; set; }
    }
    public class PriceWithPriceTypeViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
