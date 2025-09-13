using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class Profession : PrimaryKeyModel
    {
        public string ProfessionName { get; set; }
        public byte Status { get; set; }
    }
}
