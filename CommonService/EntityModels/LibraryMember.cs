using Common.Models;

namespace Common.EntityModels
{
    public class LibraryMember : BaseModel
    {
        public string LibraryMemberNo { get; set; }
        public byte BoarderTypeId { get; set; }
        public long LibraryMemberId { get; set; }
        public string MemberName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public byte Status { get; set; }
    }
}
