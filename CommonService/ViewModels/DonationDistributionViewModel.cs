using Common.EntityModels;

namespace Common.ViewModels
{
    public class DonationDistributionViewModel : BaseViewModel
    {
        public string DistributionNo { get; set; }
        public long CandidateId { get; set; }
        public long ExpenseHeadId { get; set; }
        public DateTime DistributionDate { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public List<DonationDistributionDetailsViewModel> DonationDistributionDetails { get; set; }
    }
    public class DonationDistributionTableViewModel : DonationDistributionViewModel
    {
        public string StudentNo { get; set; }
        public string PaymentModeName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string CandidateName { get; set; }
        public string DistributionDateString { get; set; }        
        public InstruementDetailsViewModel InstruementDetails { get; set; }
        public bool IsDeletable { get; set; }
        public string Responsible { get; set; }
    }
    public class DonationDistributionAddViewModel
    {
        public DonationDistributionAddViewModel()
        {
            swDonationPayableViewModels = new List<SwDonationPayableViewModel>();
        }
        public List<SwDonationPayableViewModel> swDonationPayableViewModels { get; set; }
        public DonationCandidateDetailsViewModel CandidateDetailsViewModel { get; set; }
        public List<Object> CollectionMode { get; set; }
        public List<BankAccount> BankAccounts { get; set; }
        public List<MobileBankingAccountDetailsViewModel> MobileBankingAccounts { get; set; }
    }
    public class SwDonationPayableViewModel
    {
        public long Id { get; set; }
        public long CandidateId { get; set; }
        public long AllocationId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public string DistributionName { get; set; }
        public decimal PayableAmount { get; set; }
        public decimal Amount { get; set; }
        public decimal PayingAmount { get; set; }
    }
    public class DonationDistributionForVoucher : DonationDistributionViewModel
    {
        public string ExpenseNo { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string ExpenseDateString { get; set; }
        public string ExpenseHeadName { get; set; }
        public string ItemName { get; set; }
        public long? VoucherId { get; set; }
        public bool IsChecked { get; set; }
        public bool IsLocked { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsSaved { get; set; }
    }
}
