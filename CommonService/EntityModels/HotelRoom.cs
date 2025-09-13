using Common.Models;

namespace Common.EntityModels
{
    public class HotelRoom : BaseModel
    {
        public string HotelRoomNo { get; set; }
        public string HotelRoomName { get; set; }
        public byte RoomTypeId { get; set; } // ac/ non ac, standard, normal,
        public long HotelId { get; set; }
        public long FloorId { get; set; }
        public decimal RoomSize { get; set; }
        public byte TotalSeat { get; set; }
        public byte TotalWashRoom { get; set; }
        public string HelpNumber { get; set; } //telephone, password, wifi password.
        public byte NumberOfWindow { get; set; }
        public byte[] TravelerId { get; set; }
        public byte Status { get; set; }
    }
}
