using Common.Models;

namespace Common.EntityModels
{
    public class HotelReservation : BaseModel
    {
        public string HotelReservationNo { get; set; }
        public string BookingRefNo { get; set; }
        public DateTime ReservationFromDate { get; set; }
        public byte ReservationFromTime { get; set; }
        public DateTime ReservationToDate { get; set; }
        public byte ReservationToTime { get; set; }
        public long AgentId { get; set; }
        public byte TravelerQty { get; set; }
        public string RoomDetails { get; set; } // {RoomTypeId: 1, Qty: 8, RoomTypeId: 2, qty: 5}
        public decimal TotalAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public byte BookingModeId { get; set; } // Full payment, Partial Payment, Due
        public string Instrument { get; set; }
        public byte Status { get; set; } //drafted, booked, confirmed, checkin, checkout
    }
}
