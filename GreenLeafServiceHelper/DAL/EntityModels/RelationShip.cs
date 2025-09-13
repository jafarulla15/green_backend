using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class RelationShip : PrimaryKeyModel
    {
        public string RelationShipName { get; set; }
        public byte Status { get; set; }
    }
}
