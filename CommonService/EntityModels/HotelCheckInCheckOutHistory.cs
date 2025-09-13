using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.EntityModels
{
    public class HotelCheckInCheckOutHistory
    {
        public long Id { get; set; }
        public long HotelReservationId { get; set; }
        public long HotelRoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public TimeSpan ChaeckInTime { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public TimeSpan? CheckOutTime { get; set; }
        public string HotelTravelerDetailsId { get; set; }
        public byte Status { get; set; }
    }
}
