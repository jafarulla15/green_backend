using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.ViewModels
{
    public class UserAccessRightViewModel : BaseViewModel
    {
        public byte UserTypeId { get; set; }
        public int ModuleId { get; set; }
        public int FormId { get; set; }
        public int ActionId { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class AccessRightAddDataViewModel : UserAccessRightViewModel
    {
        public AccessRightAddDataViewModel()
        {
            AppModule = new List<AppModule>();
        }
        public List<AppModule> AppModule { get; set; }
        public string UserTypeName { get; set; }
        public bool IsUpdate { get; set; } = false;
    }
}
