using Common.Models;

namespace Common.EntityModels
{
    public class Exceptions : BaseModel
    {
        public string Message { get; set; }
        public string InnerMessage { get; set; }
        public string StackTrace { get; set; }
        public string BllName { get; set; }
        public DateTime ExceptionTime { get; set; }
    }
}
