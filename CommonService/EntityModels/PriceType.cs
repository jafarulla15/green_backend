using Common.Models;

namespace Common.EntityModels
{
    public class PriceType : BaseModel
    {
        public string PriceTypeNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
