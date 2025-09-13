using Common.Models;

namespace Common.EntityModels
{
    public partial class RelationShip : PrimaryKeyModel
    {
        public string RelationShipName { get; set; }
        public byte Status { get; set; }
    }
}
