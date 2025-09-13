using Common.Models;

namespace Common.EntityModels
{
    public class SyndicateMember : BaseModel
    {
        public string SyndicateMemberNo { get; set; }
        //public bool IsInternalMember { get; set; }
        //public long? MemberNominationId { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string MemberName { get; set; }
        public long ApplyingDesignationId { get; set; }
        public long ApplyingSessionId { get; set; }
        public byte Status { get; set; }
    }
}
