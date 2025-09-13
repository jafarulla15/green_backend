using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeSalaryPayableViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string EmployeeSalaryPayableNo { get; set; }
        public long EmployeeId { get; set; }
        public long SalarySettingId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public DateTime ApplicableDate { get; set; }
        public DateTime AppliedDate { get; set; }
        public decimal PayableAmount { get; set; }
        public byte Status { get; set; }
    }
    public class EmployeeSalaryAllowancePayableViewModel : EmployeeSalaryPayableViewModel
    {
        public string PaybleNo { get; set; }
        public string EmployeeName { get; set; }
        public string ApplicableDateString { get; set; }
        public string AppliedDateString { get; set; }
        public string Description { get; set; }
        public decimal PaybleAmount { get; set; }
    }
}
