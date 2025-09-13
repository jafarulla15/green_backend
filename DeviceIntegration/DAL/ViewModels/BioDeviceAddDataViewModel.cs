using Common.EntityModels;
using DeviceIntegration.DAL.Models;

namespace DeviceIntegration.DAL.ViewModels
{
    public class BioDeviceAddDataViewModel
    {
        public List<BiometricDevice> BiometricDevices { get; set; }
        public List<ListedDeviceType> ListedDeviceTypes { get; set; }
        public List<ListedDeviceModel> ListedDeviceModels { get; set; }
        public List<ListedManufacturer> ListedManufacturers { get; set; }
    }
}
