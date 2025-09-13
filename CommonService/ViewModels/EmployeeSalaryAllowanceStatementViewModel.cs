using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeSalaryAllowanceStatementViewModel
    {
        public decimal BeforePayble { get; set; }
        public decimal AfterPayble { get; set; }
        public decimal TotalPayable { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public EmployeeFullDetailsViewModel EmployeeDetails { get; set; }
        public List<SalaryAllowanceStatement> SalaryAllowanceStatements { get; set; }
    }
    public class EmployeeSalaryAllowanceStatementSearchVM
    {
        public long Id { get; set; }
        public DateTime FormDate { get; set; }
        public DateTime ToDate { get; set; }
        public string OutputFormat { get; set; }
    }
    public class SalaryAllowanceStatement
    {
        public string DateString { get; set; }
        public DateTime Date { get; set; }
        public long EmployeeId { get; set; }
        public decimal Payable { get; set; }
        public decimal Paid { get; set; }
        public decimal Balance { get; set; }
        public string Particulars { get; set; }
        public string Instruments { get; set; }
    }
}
