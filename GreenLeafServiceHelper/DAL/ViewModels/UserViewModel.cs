using GreenLeafServiceHelper.EntityModels;

namespace GreenLeafServiceHelper.ViewModels
{
    public class UserViewModel : BaseViewModel
    {
        public string UserNo { get; set; }
        public string FullName { get; set; }
        public byte PersonTypeId { get; set; }
        public string UserRoles { get; set; }
        public long? PersonId { get; set; }
        public string Password { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string ProfilePicture { get; set; }
        public long? UserId { get; set; }
        public int? AccessRightId { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class UserDetailsViewModel : UserViewModel
    {
        public string StatusName { get; set; }
        public string CampusName { get; set; }
        public string InstituteName { get; set; }
        public string InstitueLogo { get; set; }
        public string CampusLogo { get; set; }
        public List<int> CampusType { get; set; }
        public string UserTypeName { get; set; }
        public long UserTypeId { get; set; }
        public bool IsDeletable { get; set; }
        public List<long> UserRoles { get; set; }
        public bool IsVarified { get; set; }
        //public List<UserRoleManage> UserAccessRights { get; set; }
        public string PersonTypeName { get; set; }
        public string InstituteLogoView { get; set; }
        public string CampusLogoView { get; set; }
        public string UserProfileView { get; set; }
        public string FileName { get; set; }
    }
}
