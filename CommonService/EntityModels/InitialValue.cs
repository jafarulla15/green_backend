using Common.Models;

namespace Common.EntityModels
{
    public partial class InitialValue : BaseModel
    {
        public string InitialValueNo { get; set; }
        public byte InitialValueType { get; set; }
        public long? ClassSettingId { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
