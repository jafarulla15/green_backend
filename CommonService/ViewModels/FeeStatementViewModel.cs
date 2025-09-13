using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class FeeStatementViewModel
    {
        public string FeeName { get; set; }
        public DateTime Date { get; set; }
        public string DateString { get; set; }
        public decimal Payable { get; set; }
        public decimal Paid { get; set; }
        public string Particular { get; set; }
        public decimal? Balance { get; set; }
    }
    public class FeeStatementSearchVM
    {
        public long StudentId { get; set; }
        public DateTime FormDate { get; set; }
        public DateTime ToDate { get; set; }
        public string OutputFormat { get; set; }
    }
    public class StudentFeeStatementViewModel
    {
        public decimal TotalPayable { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public StudentDetailsViewModel StudentDetails { get; set; }
        public List<FeeStatementViewModel> Statements { get; set; }
    }
}
