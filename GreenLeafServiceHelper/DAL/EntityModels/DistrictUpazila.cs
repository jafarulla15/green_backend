using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class DistrictUpazila : PrimaryKeyModel
    {
        public int DistrictId { get; set; }
        public string UpazilaName { get; set; }
        public byte Status { get; set; }
    }
}
