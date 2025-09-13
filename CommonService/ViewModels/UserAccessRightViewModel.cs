using Common.Models;

namespace Common.ViewModels
{
    public class UserAccessRightViewModel : BaseViewModel
    {
        public byte UserRoleId { get; set; }
        public int ModuleId { get; set; }
        public int FormId { get; set; }
        public int ActionId { get; set; }
    }
    public class AccessRightAddDataViewModel : UserAccessRightViewModel
    {
        public AccessRightAddDataViewModel()
        {
            AppModule = new List<AppModule>();
        }
        public List<AppModule> AppModule { get; set; }
        public string UserRoleName { get; set; }
        public bool IsUpdate { get; set; } = false;
    }
}
