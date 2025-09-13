using Common.Models;

namespace Common.EntityModels
{
    public class BiometricDevice : BaseModel
    {
        public string BiometricDeviceNo { get; set; }
        public byte DeviceType { get; set; }
        public byte DeviceMenufacturer { get; set; }             
        public int DeviceModel { get; set; }        
        public string DeviceIPAddress { get; set; }
        public int DevicePort { get; set; }        
        public int MachineNumber { get; set; }
        public int CommunicationKey { get; set; }
        public string DeviceName { get; set; }
        public string DeviceFeature { get; set; } // password, fingerprint, MachineReadableCard, Palm, Vain, Irish, DNA, EarShap, VoiceRecognition
        public byte Status { get; set; }
    }
}
