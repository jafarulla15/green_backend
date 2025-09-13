using System;

namespace Common.ViewModels
{
    public class FixedExpenseViewModel: BaseViewModel
    {
        public string FixedExpenseNo { get; set; }
        public long ServiceProviderId { get; set; }
        public long ExpenseHeadId { get; set; }
        public long? VoucherId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public long ResponsibleId { get; set; }
        public DateTime FixedExpenseDate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? ExpenseDate { get; set; }
    }
    public class FixedExpenseDetailsViewModel : FixedExpenseViewModel
    {        
        public string ExpenseNo { get; set; }
        public string ItemName { get; set; }
        public string ResponsibleName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ServiceProviderName { get; set; }
        public string VoucherNo { get; set; }
        public string ExpenseHeadName { get; set; }
        public string FixedExpenseDateString { get; set; }
        public bool IsChecked { get; set; }
        public bool IsLocked { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsSaved { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public string ExpenseDateString { get; set; }
        public string VoucherIdString { get; set; }
    }
}

