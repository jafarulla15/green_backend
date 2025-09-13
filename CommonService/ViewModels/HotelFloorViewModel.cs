namespace Common.ViewModels
{
    public class HotelFloorViewModel : BaseViewModel
    {
        public string HotelFloorNo { get; set; }
        public string HotelFloorName { get; set; }
        public long HotelId { get; set; }
        public decimal FloorSize { get; set; }
        public byte TotalRoom { get; set; }
        public byte TotalSeat { get; set; }
        public byte TotalWashRoom { get; set; }
    }
    public class HotelFloorDetailsViewModel : HotelFloorViewModel
    {
        public string HotelName { get; set; }
        public string StatusName { get; set; }
    }
}
