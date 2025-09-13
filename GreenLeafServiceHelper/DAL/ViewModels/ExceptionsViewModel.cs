using System;

namespace GreenLeafServiceHelper.ViewModels
{
    public class ExceptionsViewModel
    {
        public long Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string Message { get; set; }
        public string InnerMessage { get; set; }
        public string StackTrace { get; set; }
        public string BllName { get; set; }
        public DateTime ExceptionTime { get; set; }
        public string ExceptionTimeString { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
    }
}
