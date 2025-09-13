using System;

namespace Common.ViewModels
{
    public class VisitorAppointmentViewModel : BaseViewModel
    {
        public string VisitorAppointmentNo { get; set; }
        public long VisitorId { get; set; }
        public DateTime AppointedDate { get; set; }
        public TimeSpan AppointedTime { get; set; }
        public string CardNumber { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public string VisitTo { get; set; }
        public bool IsCardNumber { get; set; }
    }
    public class VisitorAppointmentDetailsViewModel: VisitorAppointmentViewModel
    {
        public string VisitorName { get; set; }
        public string MobileNo { get; set; }
        public string AppointedDateString { get; set; }
        public string AppointedTimeString { get; set; }
        public string InTimeString { get; set; }
        public string OutTimeString { get; set; }
        public string StatusName { get; set; }
    }
}
