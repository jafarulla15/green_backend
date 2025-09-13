using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class GeneralExpenseViewModel: BaseViewModel
    {
        public string GeneralExpenseNo { get; set; }
        public DateTime ExpenseDate { get; set; }
        public long ExpenseHeadId { get; set; }
        public bool IsStockItem { get; set; }
        public string ItemName { get; set; }
        public decimal Rate { get; set; }
        public decimal Qty { get; set; }
        public string Unit { get; set; }
        public decimal Amount { get; set; }
        public long? VoucherId { get; set; }
        public string Note { get; set; }
        public long ResponsibleId { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsChecked { get; set; }
        public bool IsLocked { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsSaved { get; set; }

    }
    public class GeneralExpenseDetailsViewModel: GeneralExpenseViewModel
    {
        public string ExpenseHeadName { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ExpenseDateString { get; set; }
        public string CapturedByName { get; set; }
        public string CaptureDateString { get; set; }
        public string ModifiedByName { get; set; }
        public string ModifiedDateString { get; set; }
        public string VoucherNo { get; set; }
        public byte? VoucherStatus { get; set; }
        public string ExpenseNo { get; set; }
        public string IsStockProductString { get; set; }
        public string ResponsiblePerson { get; set; }
    }
}
