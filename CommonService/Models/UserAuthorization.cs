namespace Common.Models
{
    public class UserAuthorization
    {
        public long UserID { get; set; }
        public string UserName { get; set; }
        public long SessionID { get; set; }
        public string Surname { get; set; }
        public string IPAddress { get; set; }
        public long CampusID { get; set; }
        public long InstituteID { get; set; }
        //public List<UserType> UserTypes { get; set; }
        public List<long> UserRoles { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
    }
}
