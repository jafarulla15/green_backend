using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class UserRoleDistributionViewModel: BaseViewModel
    {
        public long UserId { get; set; }
        public byte UserTypeId { get; set; }
        public DateTime FormDate { get; set; }
        public DateTime? ToDate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class UserRoleDistributionAddDataViewModel : BaseViewModel
    {
        public List<UserRoleViewModel> UserTypes { get; set; }
        public UserDetailsViewModel User { get; set; }
    }
}
