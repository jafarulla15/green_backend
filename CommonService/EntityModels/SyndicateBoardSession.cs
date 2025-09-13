using Common.Models;

namespace Common.EntityModels
{
    public class SyndicateBoardSession : BaseModel
    {
        public string SyndicateBoardSessionNo { get; set; }
        public string SessionName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public byte Status { get; set; }
    }
}
