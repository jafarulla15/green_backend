using Common.EntityModels;

namespace Common.ViewModels
{
    public class DiningBillCollectionViewModel : BaseViewModel
    {
        public string DiningBillCollectionNo { get; set; }
        public long BoarderId { get; set; }
        public byte PaymentModeId { get; set; }
        public string Note { get; set; }
        public decimal Amount { get; set; }
        public DateTime CollectionDate { get; set; }
        public string Instrument { get; set; }
        public long? RequestedBy { get; set; }
        public DateTime? RequestedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string CollectionNo { get; set; }
    }
    public class DiningBillCollectionTableData : DiningBillCollectionViewModel
    {
        public string RequestByString { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string BoarderName { get; set; }
        public string CollectionDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class DiningBillCollectionAddViewModel
    {
        public DiningBillCollectionAddViewModel()
        {
            DiningBillPayable = new List<DiningBillPayableViewModel>();
        }
        public List<DiningBillPayableViewModel> DiningBillPayable { get; set; }
        public DiningBoarderDetailsViewModel DiningBorderDetails { get; set; }
        public List<Object> CollectionMode { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
        public List<MobileBankingAccountDetailsViewModel> MobileBankingAccounts { get; set; }
    }
    public class DiningBillPayableViewModel
    {
        public decimal DueAmount { get; set; }
        public decimal Payable { get; set; }
        public decimal PayingAmount { get; set; }
    }
    public class DiningBillCollectionDetailsViewModel : DiningBillCollectionViewModel
    {
        public InstruementDetailsViewModel InstrumentDetails { get; set; }
        public List<DiningBillDetailsViewModel> DiningBillDetails { get; set; }
        public string PaymentModeName { get; set; }
        public string BoarderNo { get; set; }
        public string BorderName { get; set; }
        public decimal TotalPayableAmount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public string CollectionDateString { get; set; }
        public string RequestedByName { get; set; }
        public string RequestedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string ForwardedByName { get; set; }
        public string ForwardedDateString { get; set; }
        public string ApprovedByName { get; set; }
        public string ApprovedDateString { get; set; }
        public string RejectedByName { get; set; }
        public string RejectedDateString { get; set; }
        public string StatusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
    }
}
