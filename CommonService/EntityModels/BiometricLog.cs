using Common.Models;

namespace Common.EntityModels
{
    public partial class BiometricLog : BaseModel
    {
        public string BiometricLogNo { get; set; }
        public string BiometricDeviceId { get; set; }
        public long AttendentId { get; set; }
        public DateTime LogDateTime { get; set; }
        public byte BiometricType { get; set; }
        public byte Status { get; set; }
    }
}
