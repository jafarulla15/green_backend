using System;

namespace Common.ViewModels
{
    public class VehicleViewModel
    {
        public long? Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public string VehicleNo { get; set; }
        public int VehicleTypeId { get; set; }
        public string VehicleName { get; set; }
        public string RegistrationNo { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
    public class VehicleDetailsViewModel: VehicleViewModel
    {
        public string VehicleTypeName { get; set; }
    }
}
