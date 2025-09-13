using Common.ViewModels;

namespace Common.ViewModels
{
    public class BiometricDeviceCommunicationViewModel : BaseViewModel
    {
        public string BiometricDeviceCommunicationNo { get; set; }
        public long BiometricInfoId { get; set; }
        public string FeatureSent { get; set; }
        public string IndexSent { get; set; }
        public List<DeviceDetailsViewModel> DeviceDetails { get; set; }
        public string PersonName { get; set; }
        public string PersonTypeName { get; set; }
        public string StatusName { get; set; }
        public string EnableString { get; set; }
    }
    public class BioDeviceCommunicationDetailsViewModel : BiometricDeviceCommunicationViewModel
    {
        public string FeatureSentString { get; set; }
        public string IndexSentString { get; set; }
        public List<PersonDetailsOfDeviceViewModel> PersonDetails { get; set; }
    }
    public class PersonDetailsAddDataViewModel
    {
        public long BiometricInfoId { get; set; }
        public string PersonName { get; set; }
        public string PersonTypeName { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public List<byte> FingerIndex { get; set; }
        public long[] DeviceId { get; set; }
        public List<byte> SaveIndex { get; set; }
        public List<byte> SaveFeature { get; set; }
    }
    public class DeviceDetailsViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public int Privilege { get; set; }
        public bool IsEnable { get; set; }
    }
    public class PersonDetailsOfDeviceViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Privilege { get; set; }
        public string IsEnable { get; set; }
    }
}
