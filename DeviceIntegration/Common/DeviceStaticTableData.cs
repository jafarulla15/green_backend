using DeviceIntegration.DAL.Models;

namespace DeviceIntegration.Common
{
    public static class DeviceStaticTableData
    {
        public static List<ListedDeviceType> GetDeviceTypeList()
        {
            List<ListedDeviceType> listedDeviceTypes = new List<ListedDeviceType>()
            {
                new ListedDeviceType { Id = 1, DeviceTypeName = "Bio" },
                new ListedDeviceType { Id = 2, DeviceTypeName = "X-ray" },
                new ListedDeviceType { Id = 3, DeviceTypeName = "OCR" },
                new ListedDeviceType { Id = 4, DeviceTypeName = "Scanner" }
            };
            return listedDeviceTypes;
        }
        public static List<ListedDeviceModel> GetListedDeviceModels()
        {
            List<ListedDeviceModel> listedDeviceModels = new List<ListedDeviceModel>()
            {
                new ListedDeviceModel { Id = 1, ManufacturerId = 1, DeviceModelName = "K40" },
                new ListedDeviceModel { Id = 2, ManufacturerId = 1, DeviceModelName = "F18" },
                new ListedDeviceModel { Id = 3, ManufacturerId = 2, DeviceModelName = "Z12" },
                new ListedDeviceModel { Id = 4, ManufacturerId = 3, DeviceModelName = "B13" },
                new ListedDeviceModel { Id = 5, ManufacturerId = 1, DeviceModelName = "SC105" }
            };
            return listedDeviceModels;
        }
        public static List<ListedManufacturer> GetListedManufacturer()
        {
            //List<ListedDevice> listedDevices = new List<ListedDevice>()
            //{
            //    new ListedDevice { Id = 1, ManufacturerName = "Zkteco", DeviceType= 1, DeviceModel = 1 },
            //    new ListedDevice { Id = 2, ManufacturerName = "Zkteco", DeviceType= 1, DeviceModel = 2 },
            //    new ListedDevice { Id = 3, ManufacturerName = "SecuGen", DeviceType= 1, DeviceModel = 3 },
            //    new ListedDevice { Id = 4, ManufacturerName = "SecuGen", DeviceType= 1, DeviceModel = 4 }
            //};
            List<ListedManufacturer> listedDevices = new List<ListedManufacturer>()
            {
                new ListedManufacturer { Id = 1, ManufacturerName = "Zkteco" },
                new ListedManufacturer { Id = 2, ManufacturerName = "SecuGen" },
                new ListedManufacturer { Id = 3, ManufacturerName = "Nitgen"}
            };
            return listedDevices;
        }
    }
}
