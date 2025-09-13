using Common.Models;

namespace Common.EntityModels
{
    public class Unit : BaseModel
    {
        public string UnitNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte UnitTypeId { get; set; }
        public byte Status { get; set; }
    }
}
