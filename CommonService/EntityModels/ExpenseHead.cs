using Common.Models;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExpenseHead: BaseModel
    {
        public string ExpenseHeadNo { get; set; }
        public byte ExpenseTypeId { get; set; }
        public long? ParentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DiningExpense DiningExpense { get; set; }
        [NotMapped]
        public FixedExpense FixedExpense { get; set; }
        [NotMapped]
        public FixedExpenseSetting FixedExpenseSetting { get; set; }
        [NotMapped]
        public GeneralExpense GeneralExpense { get; set; }
        [NotMapped]
        public PurchaseGood PurchaseGood { get; set; }
        [NotMapped]
        public FixedExpensePayable FixedExpensePayable { get; set; }
        [NotMapped]
        public EmployeeSalaryAllowancePayment EmployeeSalaryAllowancePayment { get; set; }
    }
}
