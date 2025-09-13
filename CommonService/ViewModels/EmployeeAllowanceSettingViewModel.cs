using Common.EntityModels;

namespace Common.ViewModels
{
    public class EmployeeAllowanceSettingViewModel : BaseViewModel
    {
        public string AllowanceSettingNo { get; set; }
        public long AllowanceNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public decimal Amount { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public List<EmployeeAllowanceSettingDetailsViewModel> EmployeeAllowanceSettingDetails { get; set; }
    }
    public class EmployeeAllowanceSettingDetailsViewModel
    {
        public long? Id { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long? AllowanceSettingId { get; set; }
        public long EmployeeId { get; set; }
        public byte? Status { get; set; }
    }
    public class EmployeeAllowanceSettingTableViewModel : EmployeeAllowanceSettingViewModel
    {
        public string ValidFromString { get; set; }
        public string ValidToString { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string AllowanceName { get; set; }
        public string ApplicableTypeName { get; set; }
        public string EmployeeName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public List<EmployeeDetailsViewModel> EmployeeDetails { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class EmployeeAllowanceSettingAddDataViewModel
    {
        public List<EmployeeAllowanceName> EmployeeAllowanceNames { get; set; }
        public List<EmployeeDetailsViewModel> Employees { get; set; }
        public List<EmployeeAllowanceSetting> EmployeeAllowanceSettings { get; set; }
    }
}
