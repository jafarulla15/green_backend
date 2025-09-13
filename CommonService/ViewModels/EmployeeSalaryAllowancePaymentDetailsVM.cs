using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeSalaryAllowancePaymentDetailsVM
    {
        public long Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public bool IsSalary { get; set; }
        public long? SalaryAlowancePayableId { get; set; }
        public long SettingId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
        public byte Status { get; set; }
    }
}
