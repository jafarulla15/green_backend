using Common.EntityModels;

namespace Common.ViewModels
{
    public class DonationCollectionViewModel : BaseViewModel
    {
        public long? DonationCollectionId { get; set; }
        public string DonationCollectionNo { get; set; }
        public string DonationCollectionNoUser { get; set; }
        public long DonorId { get; set; }
        public byte CollectionModeId { get; set; }
        public byte DonationTypeId { get; set; }
        public string Instrument { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public DateTime CollectionDate { get; set; }
        public long ResponsibleId { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? ForwardedBy { get; set; }
        public DateTime? ForwardedDate { get; set; }
        public long? ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public long? RejectedBy { get; set; }
        public DateTime? RejectedDate { get; set; }
        public long? RequestedBy { get; set; }
        public List<DonationCollectionDetailsViewModel> DonationCollectionDetails { get; set; }
    }
    public class DonationCollectionTableViewModel : DonationCollectionViewModel
    {
        public string CollectionModeName { get; set; }
        public string DonationTypeName { get; set; }
        public string ResponsibleName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string DonorName { get; set; }
        public string CollectionDateString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string ForwardedByName { get; set; }
        public string ForwardedDateString { get; set; }
        public string ApprovedByName { get; set; }
        public string ApprovedDateString { get; set; }
        public string RejectedByName { get; set; }
        public string RejectedDateString { get; set; }
        public string RequestByString { get; set; }
        public InstruementDetailsViewModel InstrumentDetails { get; set; }
        public List<DonationPayableViewModel> donationPayables { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class DonationCollectionAddViewModel
    {
        public DonationCollectionAddViewModel()
        {
            DonationPayableViewModels = new List<DonationPayableViewModel>();
        }
        public List<DonationPayableViewModel> DonationPayableViewModels { get; set; }
        public DonorDetailsViewModel DonorDetailsViewModel { get; set; }
        public List<Object> CollectionMode { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
        public List<MobileBankingAccountDetailsViewModel> MobileBankingAccounts { get; set; }
    }
    public class DonationPayableViewModel
    {
        public long DonationSettingId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public string DonationName { get; set; }
        public decimal Payable { get; set; }
        public decimal PayingAmount { get; set; }
    }
}
