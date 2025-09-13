using Common.EntityModels;

namespace Common.ViewModels
{
    public class UserCreateRequestViewModel : BaseViewModel
    {
        public string UserCreateRequestNo { get; set; }
        public string VarificationCode { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public DateTime? CodeGenerateDate { get; set; }
        public long RequestedAccessTypeId { get; set; }
        public bool IsVarified { get; set; }
        public Employee Employee { get; set; }
        public string Url { get; set; }
        public string PersonTypeName { get; set; }
        public string ProfilePicture { get; set; }
        public string ProfilePictureName { get; set; }
    }
    public class UserCreateRequestDetailsViewModel : UserCreateRequestViewModel
    {
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string IsVarifiedString { get; set; }
    }
    public class UserCreateRequestUserData : BaseViewModel
    {
        public string UserCreateRequestNo { get; set; }
        public string VarificationCode { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public bool IsVarified { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public long UserRoleId { get; set; }
    }
}
