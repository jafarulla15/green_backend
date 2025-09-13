using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExpenseVoucher : BaseModel
    {
        public string ExpenseVoucherNo { get; set; }
        public string VoucherName { get; set; }
        public byte ExpenseTypeId { get; set; }
        public string VoucherNoUser { get; set; }
        public decimal? Amount { get; set; }
        public int? ItemOfQty { get; set; }
        public byte? PaymentModeId { get; set; }
        public string ExpenseDocument { get; set; }
        public string Note { get; set; }
        public long ResponsibleId { get; set; }
        public DateTime? ExpenseDate { get; set; }
        public string Instrument { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DiningExpense DiningExpense { get; set; }
        [NotMapped]
        public FixedExpense FixedExpense { get; set; }
        [NotMapped]
        public PurchaseGood PurchaseGood { get; set; }
        [NotMapped]
        public GeneralExpense GeneralExpense { get; set; }
        [NotMapped]
        public EmployeeSalaryAllowancePayment EmployeeSalaryAllowancePayment { get; set; }

    }
}
