using Common.Models;

namespace Common.EntityModels
{
    public class Warehouse : BaseModel
    {
        public string WarehouseNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public bool IsDefault { get; set; }
        public byte Status { get; set; }
    }
}
