namespace DeviceIntegration.DAL.ViewModels
{
    public class BiometricDeviceLogSearchModel
    {
        public long DeviceId { get; set; }
        public DateTime FormDate { get; set; }
        public DateTime ToDate { get; set; }
        public string OutputFormat { get; set; }
    }
}
