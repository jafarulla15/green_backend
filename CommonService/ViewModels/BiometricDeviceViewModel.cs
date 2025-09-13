using Common.EntityModels;

namespace Common.ViewModels
{
    public class BiometricDeviceViewModel : BaseViewModel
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
        public string[] DeviceFeature { get; set; } // password, fingerprint, MachineReadableCard, Palm, Vain, Irish, DNA, EarShap, VoiceRecognition
    }
    public class BiometricDeviceDetailsViewModel : BiometricDeviceViewModel
    {
        public string DeviceTypeName { get; set; }
        public string ManufacturerName { get; set; }
        public string ConnentionStatus { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public string DeviceFeatureString { get; set; }
    }
}
