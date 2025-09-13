using Common.Models;

namespace Common.EntityModels
{
    public class InventoryPriceSetting : BaseModel
    {
        public string InventoryPriceSettingNo { get; set; }
        public long ProductItemId { get; set; }
        public string PriceDetails { get; set; }
        public byte Status { get; set; }
    }
}
