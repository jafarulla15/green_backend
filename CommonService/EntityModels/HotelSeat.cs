using Common.Models;

namespace Common.EntityModels
{
    public class HotelSeat : BaseModel
    {
        public string HotelSeatNo { get; set; }
        public string HotelSeatName { get; set; }
        public long HotelId { get; set; }
        public long FloorId { get; set; }
        public long RoomId { get; set; }
        public byte BedTypeId { get; set; } // single / dauble, small size(50*60), medium size(60*70), large size (70*80)
        //public long TravelerId { get; set; }
        public byte Status { get; set; }
    }
}
