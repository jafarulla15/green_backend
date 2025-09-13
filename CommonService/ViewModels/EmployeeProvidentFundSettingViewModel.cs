using System;

namespace Common.ViewModels
{
    public class EmployeeProvidentFundSettingViewModel: BaseViewModel
    {
        public string ProvidentFundSettingNo { get; set; }
        public byte ProvidentFundNameId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public bool IsBasicSalary { get; set; }
        public bool IsPercentage { get; set; }
        public decimal SalaryRangeFrom { get; set; }
        public decimal SalaryRangeTo { get; set; }
        public decimal EmployeeAmount { get; set; }
        public decimal InstituteAmount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class EmployeeProvidentFundSettingDetailsViewModel: EmployeeProvidentFundSettingViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ProvidentFundName { get; set; }
        public string ApplicableTypeName { get; set; }
        public string Validity { get; set; }
        public string ValidFromString { get; set; }
        public string ValidToString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
