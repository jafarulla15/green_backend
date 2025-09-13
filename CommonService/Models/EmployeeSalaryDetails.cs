using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
    public class EmployeeSalaryDetails
    {
        public decimal PresentSalary { get; set; }
        public decimal AbsentSalary { get; set; }
        public decimal Overday { get; set; }
        public decimal Allowance { get; set; }
        public decimal ProvidentFund { get; set; }
        public decimal Total { get; set; }
    }
}
