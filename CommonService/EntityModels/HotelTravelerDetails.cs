using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.EntityModels
{
    public class HotelTravelerDetails
    {
        public long Id { get; set; }
        public long HotelReservationId { get; set; }
        public string eReservationNo { get; set; }
        public string TravelerName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNo { get; set; }
        public string Email{ get; set; }
        public string Address { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNo{ get; set; }
        public byte Status { get; set; }
    }
}
