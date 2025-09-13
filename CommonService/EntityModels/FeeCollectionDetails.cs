using Common.Models;

namespace Common.EntityModels
{
    public partial class FeeCollectionDetails : PrimaryKeyModel
    {
        public long FeeCollectionId { get; set; }
        public long FeeId { get; set; }
        public decimal FeeAmount { get; set; }
    }
}
