using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ViewModels
{
    public class HotelRoomViewModel : BaseViewModel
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
    }
    public class HotelRoomDetailsViewModel: HotelRoomViewModel
    {
        public string HotelName { get; set; }
        public string FloorName { get; set; }
        public string RoomTypeName { get; set; }
        public string StatusName { get; set; }
    }
}
