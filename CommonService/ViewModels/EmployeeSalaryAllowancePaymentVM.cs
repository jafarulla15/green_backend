using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class EmployeeSalaryAllowancePaymentVM: BaseViewModel
    {
        public string PaymentNo { get; set; }
        public long EmployeeId { get; set; }
        public long ExpenseHeadId { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public DateTime PaymentDate { get; set; }
        public long ResponsibleId { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsChecked { get; set; }
        public bool IsLocked { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsSaved { get; set; }
        public List<EmployeeSalaryAllowancePaymentDetailsVM> SalaryAllowancePaymentDetails { get; set; }
    }
    public class EmployeeSalaryAllowancePaymentTableDataVM : EmployeeSalaryAllowancePaymentVM
    {
        public string ResponsibleName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string EmployeeName { get; set; }
        public string PaymentModeName { get; set; }
        public string PaymentDateString { get; set; }
        public string CollectionDateString { get; set; }
        public string VoucherNo { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        //public string ForwardedByName { get; set; }
        //public string ForwardedDateString { get; set; }
        //public string ApprovedByName { get; set; }
        //public string ApprovedDateString { get; set; }
        //public string RejectedByName { get; set; }
        //public string RejectedDateString { get; set; }
        //public InstruementDetailsViewModel InstrumentDetails { get; set; }
        //public List<SalaryPayableViewModel> SalaryPaymentDetails { get; set; }
    }
    public class EmployeeSalaryAllowancePaymentForVoucher: EmployeeSalaryAllowancePaymentTableDataVM
    {
        public string ExpenseNo { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string ExpenseDateString { get; set; }
        public string ExpenseHeadName { get; set; }
        public string ItemName { get; set; }
        public long? VoucherId { get; set; }
        public bool IsSalary { get; set; }
    }
    public class EmployeeSalaryAllowancePaymentAddViewModel
    {
        public EmployeeSalaryAllowancePaymentAddViewModel()
        {
            SalaryPayableViewModels = new List<SalaryPayableViewModel>();
        }
        public List<SalaryPayableViewModel> SalaryPayableViewModels { get; set; }
        public EmployeeFullDetailsViewModel EmployeeDetailsViewModel { get; set; }
        //public List<Object> PaymentMode { get; set; }
        //public List<BankAccount> BankAccounts { get; set; }
        //public List<MobileBankingAccountDetailsViewModel> MobileBankingAccounts { get; set; }
    }
    public class SalaryPayableViewModel
    {
        public long? SalaryAlowancePayableId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public DateTime? ApplicableDate { get; set; }
        public bool IsSalary { get; set; }
        public string Name { get; set; }
        public decimal Payable { get; set; }
        public decimal Amount { get; set; }
        public decimal PayingAmount { get; set; }
    }
    public class InstruementDetailsViewModel : InstruementViewModel
    {
        public string ChequeDateString { get; set; }
        public string TransferDateString { get; set; }
        public string DepositDateString { get; set; }
        public string ExternalName { get; set; }
        public string MobileAccountName { get; set; }
        public string PaymentModeName { get; set; }
        public string PaymentDocView { get; set; }
    }
    public class EmployeeSalaryAllowancePaymentUpdateViewModel
    {
        public long Id { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Note { get; set; }
        public long ExpenseHeadId { get; set; }
        public SalaryPayableViewModel SalaryPayableViewModel { get; set; }
    }
}
