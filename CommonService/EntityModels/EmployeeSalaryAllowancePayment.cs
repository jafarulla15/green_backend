using Common.Models;

namespace Common.EntityModels
{
    public partial class EmployeeSalaryAllowancePayment : BaseModel, IVoucherBaseClass
    {
        public string EmployeeSalaryAllowancePaymentNo { get; set; }
        public long EmployeeId { get; set; }
        public long? AllowanceSettingId { get; set; }
        public bool IsSalary { get; set; }
        public long? VoucherId { get; set; }
        public long ExpenseHeadId { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public DateTime PaymentDate { get; set; }
        public long ResponsibleId { get; set; }
        public byte Status { get; set; }

        //public long? ForwardedBy { get; set; }
        //public DateTime? ForwardedDate { get; set; }
        //public long? ApprovedBy { get; set; }
        //public DateTime? ApprovedDate { get; set; }
        //public long? RejectedBy { get; set; }
        //public DateTime? RejectedDate { get; set; }
    }
}
