namespace DeviceIntegration.DAL.Models
{
    public class ListedManufacturer
    {
        public byte Id { get; set; }
        public string ManufacturerName { get; set; }
        public byte DeviceType { get; set; }
        public int DeviceModel { get; set; }
    }
}
