using GreenLeafServiceHelper.EntityModels;

namespace GreenLeafServiceHelper.ViewModels
{
    public class UserCreateRequestCreateViewModel
    {
        public List<Institute> Institutes { get; set; }
        public List<Campus> Campuses { get; set; }
        //public List<UserRole> UserRoles { get; set; }
        public List<UserCreateRequestViewModel> UserList { get; set; }
    }
}
