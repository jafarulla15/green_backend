using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public class MessageApiSetting : BaseModel
    {
        public string MessageApiSettingNo { get; set; }
        public string ApiToken { get; set; }
        public string Sid { get; set; }
        public int RemainingQty { get; set; }
        public byte Status { get; set; }

    }
}
