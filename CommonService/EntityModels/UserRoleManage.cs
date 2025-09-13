using Common.Models;

namespace Common.EntityModels
{
    public partial class UserRoleManage : BaseModel
    {
        public string UserRoleManageNo { get; set; }
        public byte UserRoleId { get; set; }
        public string ModuleId { get; set; }
        public string FormId { get; set; }
        public string ActionId { get; set; }
        public byte Status { get; set; }
    }
}
