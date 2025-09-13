using Common.Models;

namespace Common.EntityModels
{
    public partial class UserRole : BaseModel
    {
        public string UserRoleNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte Status { get; set; }
    }
}
