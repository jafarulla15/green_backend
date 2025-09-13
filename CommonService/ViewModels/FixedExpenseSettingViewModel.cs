using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class FixedExpenseSettingViewModel: BaseViewModel
    {
        public long? FixedExpenseSettingId { get; set; }
        public string FixedExpenseSettingNo { get; set; }
        public byte PayableType { get; set; }
        public long ServiceProviderId { get; set; }
        public long ExpenseHeadId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class FixedExpenseSettingDetailsViewModel: FixedExpenseSettingViewModel
    {
        public string ServiceProviderName { get; set; }
        public string ExpenseHeadName { get; set; }
        public string ValidFromString { get; set; }
        public string ValidToString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string PayableTypeName { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public bool? IsDeletable { get; set; }
    }
}
