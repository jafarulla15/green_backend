using Common.EntityModels;

namespace Common.ViewModels
{
    public class ReportingDataFromEducationViewModel
    {
        public List<Fees> FeesList { get; set; }
        public List<FeeSetting> FeeSettingList { get; set; }
        public List<FeeCollectionDetails> FeeCollectionDetailsList { get; set; }
        public List<FeePayable> FeePayableList { get; set; }
        public List<FeeCollection> FeeCollectionList { get; set; }
        public List<Student> StudentList { get; set; }
        public List<FeeDeduction> FeeDeductionList { get; set; }
        public List<ClassSettingDetailsViewModel> ClassSettingDetailsList { get; set; }
        public List<Subject> SubjectList { get; set; }
        public List<Donor> SwDonorList { get; set; }
        public List<DonationHead> SwDonationHeadList { get; set; }
        public List<DonationSetting> SwDonationSettingList { get; set; }
        public List<DonationCandidate> SwDonationCandidateList { get; set; }
        public List<DonationAllocation> SwDonationAllocationList { get; set; }
        public List<DonationCollection> SwDonationCollectionList { get; set; }
        public List<SwAllocationPayable> SwDonationPayableList { get; set; }
        public List<DonationDistribution> SwDonationDistributionList { get; set; }
    }
}
