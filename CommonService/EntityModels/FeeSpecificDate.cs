using Common.Models;

namespace Common.EntityModels
{
    public partial class FeeSpecificDate : PrimaryKeyModel
    {
        public long FeeSettingId { get; set; }
        public DateTime FeeSpecifiedDate { get; set; }
        public string CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
    }
}
