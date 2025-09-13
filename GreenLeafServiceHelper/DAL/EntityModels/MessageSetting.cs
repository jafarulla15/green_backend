using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public class MessageSetting : BaseModel
    {
        public string MessageSettingNo { get; set; }
        public string Settings { get; set; }
        public byte Status { get; set; }
        // {table: applicant, senttowhom: student, message: "testmessage"},{table: Fees, senttowhom: student, message: "testmessage"}
    }
}
