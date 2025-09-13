using Common.Models;

namespace Common.EntityModels
{
    public class InventoryManufacturer : BaseModel
    {
        public string InventoryManufacturerNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte Status { get; set; }
    }
}
