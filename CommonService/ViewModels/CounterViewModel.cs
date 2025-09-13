using System;

namespace Common.ViewModels
{
    public class CounterViewModel
    {
        public long? Id { get; set; }
        public long OrganizationId { get; set; }
        public long ShopId { get; set; }
        public string CounterNo { get; set; }
        public string CounterName { get; set; }
        public long? ResponsibleEmpId { get; set; }
        public DateTime? SessionStartTime { get; set; }
        public DateTime? SessionEndTime { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
    public class CounterDetailsViewModel: CounterViewModel
    {
        public string ResponsibleEmpName { get; set; }
        public string SessionStartTimeString { get; set; }
        public string SessionEndTimeString { get; set; }
    }
}
