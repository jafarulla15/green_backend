using Common.Models;

namespace Common.EntityModels
{
    public partial class UserCreateRequest : BaseModel
    {
        public string UserCreateRequestNo { get; set; }
        public string VarificationCode { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public DateTime CodeGenerateDate { get; set; }
        public bool IsVarified { get; set; }
        public long UserRoleId { get; set; }
        public byte Status { get; set; }
    }
}
