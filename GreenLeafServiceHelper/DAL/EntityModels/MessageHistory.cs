using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public class MessageHistory : BaseModel
    {
        public string TableName { get; set; }
        public int ActionId { get; set; }
        public long PersonId { get; set; }
        public string MobileNo { get; set; }
        public string SentMessage { get; set; }
        public DateTime SentTime { get; set; }
        public string APIResponse { get; set; }
    }
}
