using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeDocument : PrimaryKeyModel
    {
        public long EmployeeId { get; set; }
        public string DocumentName { get; set; }
        public string FileName { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
    }
}
