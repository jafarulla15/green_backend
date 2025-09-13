using Common.Models;

namespace Common.EntityModels
{
    public class MemberDesignation : BaseModel
    {
        public string MemberDesignationNo { get; set; }
        public string DesignationName { get; set; }
        public byte Status { get; set; }
    }
}
