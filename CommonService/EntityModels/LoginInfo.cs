using Common.Models;

namespace Common.EntityModels
{
    public partial class LoginInfo : PrimaryKeyModel
    {
        public long UserId { get; set; }
        public DateTime? LoginTime { get; set; }
        public DateTime? LogOutTime { get; set; }
        public byte? Status { get; set; }
        public string Ipaddress { get; set; }
    }
}
