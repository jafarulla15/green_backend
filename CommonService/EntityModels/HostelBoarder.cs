using Common.Models;

namespace Common.EntityModels
{
    public class HostelBoarder : BaseModel
    {
        public string HostelBoarderNo { get; set; }
        public byte BoarderTypeId { get; set; }
        public long BoarderId { get; set; }
        public string BoarderName { get; set; }
        public long? HostelId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public byte Status { get; set; }
    }
}
