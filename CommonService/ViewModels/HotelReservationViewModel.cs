namespace Common.ViewModels
{
    public class HotelReservationViewModel : BaseViewModel
    {
        public string HotelReservationNo { get; set; }
        public string BookingRefNo { get; set; }
        public DateTime ReservationFromDate { get; set; }
        public byte ReservationFromTime { get; set; }
        public DateTime ReservationToDate { get; set; }
        public byte ReservationToTime { get; set; }
        public long AgentId { get; set; }
        public byte TravelerQty { get; set; }
        public List<RoomDetailsModel> RoomDetails { get; set; } // {RoomTypeId: 1, Qty: 8, RoomTypeId: 2, qty: 5}
        public decimal TotalAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public byte BookingModeId { get; set; } // Full payment, Partial Payment, Due
        public string Instrument { get; set; }
    }
    public class HotelReservationDetailsViewModel : HotelReservationViewModel
    {
        public string ReservationFromDateString { get; set; }
        public string ReservationToDateString { get; set; }
        public string AgentName { get; set; }
        public string StatusName { get; set; }
    }
    public class RoomVailabilityModel
    {
        public DateTime ReservationFromDate { get; set; }
        public byte ReservationFromTime { get; set; }
        public DateTime ReservationToDate { get; set; }
        public byte ReservationToTime { get; set; }
        public List<RoomDetailsModel> RoomDetails { get; set; }
        public bool IsAvailable { get; set; }
        public string Message { get; set; }
    }
    public class RoomDetailsModel
    {
        public string Name { get; set; }
        public byte RoomTypeId { get; set; }
        public byte PerAmount { get; set; }
        public byte Qty { get; set; }
        public string Message { get; set; }
        public bool IsAvailable { get; set; }
    }
}
