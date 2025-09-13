using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ViewModels
{
    public class HotelSeatViewModel : BaseViewModel
    {
        public string HotelSeatNo { get; set; }
        public string HotelSeatName { get; set; }
        public long HotelId { get; set; }
        public long FloorId { get; set; }
        public long RoomId { get; set; }
        public byte BedTypeId { get; set; }
    }
    public class HotelSeatDetailsViewModel: HotelSeatViewModel
    {
        public string HotelName { get; set; }
        public string FloorName { get; set; }
        public string RoomName { get; set; }
        public string BedTypeName { get; set; }
        public string StatusName { get; set; }
    }
}
