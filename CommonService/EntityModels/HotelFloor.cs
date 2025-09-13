using Common.Models;

namespace Common.EntityModels
{
    public class HotelFloor : BaseModel
    {
        public string HotelFloorNo { get; set; }
        public string HotelFloorName { get; set; }
        public long HotelId { get; set; }
        public decimal FloorSize { get; set; }
        public byte TotalRoom { get; set; }
        public byte TotalSeat { get; set; }
        public byte TotalWashRoom { get; set; }
        public byte Status { get; set; }
    }
}
