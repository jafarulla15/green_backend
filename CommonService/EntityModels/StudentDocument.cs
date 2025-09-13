using Common.Models;

namespace Common.EntityModels
{
    public partial class StudentDocument : PrimaryKeyModel
    {
        public long StudentId { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
    }
}
