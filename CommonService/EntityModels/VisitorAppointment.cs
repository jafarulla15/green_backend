using Common.Models;

namespace Common.EntityModels
{
    public class VisitorAppointment : BaseModel
    {
        public string VisitorAppointmentNo { get; set; }
        public long VisitorId { get; set; }
        public DateTime AppointedDate { get; set; }
        public TimeSpan AppointedTime { get; set; }
        public string CardNumber { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public string VisitTo { get; set; }
        public byte Status { get; set; }
    }
}
