using Common.Models;

namespace Common.EntityModels
{
    public partial class DistrictUpazilaUnion : PrimaryKeyModel
    {
        public int UnionId { get; set; }
        public int UpazilaId { get; set; }
        public string UnionName { get; set; }
        public string BnName { get; set; }
    }
}
