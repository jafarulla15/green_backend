using Common.Models;
namespace Common.EntityModels
{
    public class ClassWorkAndHomeWork : BaseModel
    {
        public string ClassWorkAndHomeWorkNo { get; set; }
        public DateTime ClassDate { get; set; }
        public long ClassRoutineDetailsId { get; set; }
        public string ClassWorkTopics { get; set; }
        public string HomeWorkTopics { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
