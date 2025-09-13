namespace GreenLeafServiceHelper.Models
{
    public class RequestMessage
    {
        public string Content { get; set; }
        public int MessageType { get; set; }
        public string httpContext { get; set; }
    }
}
