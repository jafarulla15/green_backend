using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class StudentStateMentViewModel
    {
        public decimal TotalPayable { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalBalance { get; set; }
        public StudentFullDetailsViewModel StudentDetails { get; set; }
        public List<Statement> Statements { get; set; }
    }
    public class StudentStateMentSearchViewModel
    {
        public long StudentId { get; set; }
        public DateTime FormDate { get; set; }
        public DateTime ToDate { get; set; }
        public string OutputFormat { get; set; }
    }
}
