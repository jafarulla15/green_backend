using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public class AuditLog : BaseModel
    {
        public long? UserId { get; set; }
        public string MacIp { get; set; }
        public string Location { get; set; }
        public DateTime ActionTime { get; set; }
        public string Action { get; set; }
        public string Result { get; set; }
    }
}
