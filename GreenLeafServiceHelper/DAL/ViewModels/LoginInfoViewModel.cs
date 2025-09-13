
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.ViewModels
{
    public class LoginInfoViewModel
    {
        public User User { get; set; }
        public LoginInfo LoginInfo { get; set; }
    }
    public class UserInfoViewModel
    {
        public User User { get; set; }
        public Institute Institute { get; set; }
        public Campus Campus { get; set; }
    }
}
