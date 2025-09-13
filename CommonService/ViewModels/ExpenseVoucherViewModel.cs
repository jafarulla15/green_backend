using Common.EntityModels;

namespace Common.ViewModels
{
    public class ExpenseVoucherViewModel : BaseViewModel
    {
        public string ExpenseVoucherNo { get; set; }
        public string VoucherName { get; set; }
        public byte ExpenseTypeId { get; set; }
        public string VoucherNoUser { get; set; }
        public decimal? Amount { get; set; }
        public int? ItemOfQty { get; set; }
        public string Instrument { get; set; }
        public byte? PaymentModeId { get; set; }
        public string Note { get; set; }
        public long ResponsibleId { get; set; }
        public long CaptureBy { get; set; }
        public DateTime CaptureDate { get; set; }
        public long? SubmittedBy { get; set; }
        public DateTime? SubmitedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? CancelledBy { get; set; }
        public DateTime? CancelledDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? AuditedBy { get; set; }
        public DateTime? AuditedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string ExpenseDocument { get; set; }
        public string PaymentDocument { get; set; }
        public long? SavedBy { get; set; }
        public DateTime? SavedDate { get; set; }
    }
    public class ExpenseVoucherDetailsViewModel : ExpenseVoucherViewModel
    {
        public string ExpenseTypeName { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string CaptureByName { get; set; }
        public string CapturedDateString { get; set; }
        public string ExpenseDateString { get; set; }
        public DateTime? ExpenseDate { get; set; }
        public string SubmittedByName { get; set; }
        public string SubmitedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string CancelledByName { get; set; }
        public string CancelledDateString { get; set; }
        public string ApprovedByName { get; set; }
        public string ApprovedDateString { get; set; }
        public string AuditedByName { get; set; }
        public string AuditedDateString { get; set; }
        public string RejectedByName { get; set; }
        public string RejectedDateString { get; set; }
        public InstruementDetailsViewModel InstrumentDetails { get; set; }
        public List<VoucherItemDetailsViewModel> ItemDetails { get; set; }
        public string PaymentModeName { get; set; }
        public bool IsDeletable { get; set; }
        public string Responsible { get; set; }
        public string ExpenseDocView { get; set; }
        public string PaymentDocView { get; set; }
    }
    public class VoucherItemDetailsViewModel
    {
        public string Note { get; set; }
        public string ExpenseHeadName { get; set; }
        public string ExpenseNo { get; set; }
        public string Name { get; set; }
        public StockProduct StockProduct { get; set; }
        public string ExpenseDateString { get; set; }
        public string ResponsibleName { get; set; }
        public decimal? ItemQty { get; set; }
        public string StatusName { get; set; }
        public bool? IsIstock { get; set; }
        public decimal? Rate { get; set; }
        public string Unit { get; set; }
        public decimal? Amount { get; set; }
    }
}
