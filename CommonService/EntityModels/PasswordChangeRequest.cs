using Common.Models;

namespace Common.EntityModels
{
    public partial class PasswordChangeRequest : BaseModel
    {
        public long UserId { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        public long RequestedBy { get; set; }
        public DateTime RequestedDate { get; set; }
        public byte Status { get; set; }
    }
}
