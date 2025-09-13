using System.Collections.Generic;

namespace GreenLeafServiceHelper.ViewModels
{
    public class InstantMessageViewModel
    {
        public long Id { get; set; }
        public string No { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string Mobile { get; set; }
        public byte Status { get; set; }
        public string StatusName { get; set; }
    }
    public class InstantMessageModel
    {
        public string Numbers { get; set; }
        public string Message { get; set; }
    }
    public class StatusViewModel
    {
        public byte Id { get; set; }
        public string StatusName { get; set; }
    }
}
