using Common.EntityModels;

namespace Common.ViewModels
{
    public class ReportingDataFromHumanResourceViewModel
    {
        public List<Employee> EmployeeList { get; set; }
        public List<EmployeeProvidentFund> EmployeeProvidentFundList { get; set; }
        public List<EmployeeSalaryPayable> EmployeeSalaryPayableList { get; set; }
        public List<EmployeeAllowancePayable> EmployeeAllowancePayableList { get; set; }
        public List<EmployeeSalaryAllowancePayment> EmployeeSalaryAllowancePaymentList { get; set; }
        public List<EmployeeProvidentFundSetting> EmployeeProvidentFundSettingList { get; set; }
        public List<EmployeeProvidentFundName> EmployeeProvidentFundNameList { get; set; }
        public List<EmployeeSalarySetting> EmployeeSalarySettingList { get; set; }
        public List<EmployeeAllowanceSetting> EmployeeAllowanceSettingList { get; set; }
        public List<EmployeeAllowanceName> EmployeeAllowanceNameList { get; set; }
    }
}
