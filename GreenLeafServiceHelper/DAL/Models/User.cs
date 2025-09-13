namespace GreenLeafServiceHelper.Models
{
    public partial class User : BaseModel
    {
        public string UserNo { get; set; }
        public string FullName { get; set; }
        //public string Surname { get; set; }
        public byte PersonTypeId { get; set; }
        public string UserRoles { get; set; }
        public long? PersonId { get; set; }
        //public byte? PersonTypeId { get; set; }
        public string Password { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string ProfilePicture { get; set; }
        public byte Status { get; set; }
    }
}
