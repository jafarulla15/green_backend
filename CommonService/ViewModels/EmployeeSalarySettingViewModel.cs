namespace Common.ViewModels
{
    public class EmployeeSalarySettingViewModel : BaseViewModel
    {
        public string SalarySettingNo { get; set; }
        public byte ApplicableTypeId { get; set; }
        public List<long> EmployeesId { get; set; }
        public byte SettingType { get; set; }
        public decimal Amount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
    public class EmployeeSalarySettingDetailsModel : EmployeeSalarySettingViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string SettingTypeName { get; set; }
        public string ApplicableTypeName { get; set; }
        public string ValidFromString { get; set; }
        public string ValidToString { get; set; }
        public int EmployeeCount { get; set; }
        public List<EmployeeDetailsViewModel> EmployeeDetails { get; set; }
        public bool IsDeletable { get; set; }
    }

}
