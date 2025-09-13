namespace Common.ViewModels
{
    public class HotelNameViewModel : BaseViewModel
    {
        public string HotelNameNo { get; set; }
        public string Name { get; set; }
        public byte HotelTypeId { get; set; } // four star, Five star, Men-Women,
        public string Location { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string HotLineNumber { get; set; }
        public string WebAddress { get; set; }
        public byte TotalFloor { get; set; }
        public byte TotalRoom { get; set; }
        public byte TotalSeat { get; set; }
        public byte TotalWashRoom { get; set; }
    }
    public class HotelNameDetailsViewModel : HotelNameViewModel
    {
        public string StatusName { get; set; }
        public string HotelTypeName { get; set; }
    }
}
