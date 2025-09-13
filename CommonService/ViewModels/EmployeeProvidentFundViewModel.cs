using System;

namespace Common.ViewModels
{
    public class EmployeeProvidentFundViewModel
    {
        public long? Id { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public string EmployeeProvidentFundNo { get; set; }
        public long ProvidentFundSettingId { get; set; }
        public long EmployeeId { get; set; }
        public decimal EmployeeAmount { get; set; }
        public decimal InstituteAmount { get; set; }
        public DateTime ApplicableDate { get; set; }
        public byte? Status { get; set; }
    }
    public class EmployeeProvidentFundDetailsViewModel : EmployeeProvidentFundViewModel
    {
        public string EmployeeName { get; set; }
        public string ApplicableDateString { get; set; }
    }
    public class EmployeeProvidentFundTableData: EmployeeProvidentFundViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public DateTime AppliedDate { get; set; }
        public string AppliedDateString { get; set; }
        public string ApplicableName { get; set; }
        public string ProvidentFundName { get; set; }
        public string ApplicableTypeName { get; set; }
        public int NumberOfEmployee { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeNo { get; set; }
    }
}
