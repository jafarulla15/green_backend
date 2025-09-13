using Common.Models;

namespace Common.EntityModels
{
    public partial class DistrictUpazila : PrimaryKeyModel
    {
        public int DistrictId { get; set; }
        public string UpazilaName { get; set; }
        public byte Status { get; set; }
    }
}
