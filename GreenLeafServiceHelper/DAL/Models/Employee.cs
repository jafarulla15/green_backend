namespace GreenLeafServiceHelper.Models
{
    public partial class Employee : BaseModel
    {
        public string EmployeeNo { get; set; }
        public string EmployeeName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string IndexNo { get; set; }
        public string MobileNo { get; set; }
        public string ResidanceMobileNo { get; set; }
        public string Email { get; set; }
        public DateTime JoiningDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string ClassLevelId { get; set; }
        public string ClassGroupId { get; set; }
        public string ClassSettingId { get; set; }
        public byte SalaryTypeId { get; set; }
        public long DesignationId { get; set; }
        public string SubjectId { get; set; }
        public byte Status { get; set; }
    }
}
