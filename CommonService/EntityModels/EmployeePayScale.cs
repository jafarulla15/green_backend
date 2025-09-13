using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeePayScale : BaseModel
    {
        public string PayScaleNo { get; set; }
        public byte EmployeeGradeId { get; set; }
        public string PayableTypeId { get; set; }
        public decimal BasicSalaryStartAmount { get; set; }
        public decimal BasicSalaryMaximumAmount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }
    }
}
