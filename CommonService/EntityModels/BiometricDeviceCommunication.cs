using Common.Models;

namespace Common.EntityModels
{
    public class BiometricDeviceCommunication : BaseModel
    {
        public string BiometricDeviceCommunicationNo { get; set; }
        public string DeviceDetails { get; set; }
        public long BiometricInfoId { get; set; }
        public string FeatureSent { get; set; }
        public string IndexSent { get; set; }
        public byte Status { get; set; }      
    }
}
