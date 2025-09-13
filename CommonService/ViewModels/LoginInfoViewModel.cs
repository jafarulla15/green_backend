using Common.EntityModels;

namespace Common.ViewModels
{
    public class LoginInfoViewModel
    {
        public User User { get; set; }
        public LoginInfo LoginInfo { get; set; }
    }
    public class EmployeeAddDataViewModel
    {
        public User User { get; set; }
        public Institute Institute { get; set; }
        public Campus Campus { get; set; }
        public List<Campus> Campuses { get; set; }
        public string CampusAddress { get; set; }
    }
}
