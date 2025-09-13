using Common.EntityModels;

namespace Common.ViewModels
{
    public class ReportingDataFromDonationViewModel
    {
        public List<Donor> DonorList { get; set; }
        public List<DonationHead> DonationHeadList { get; set; }
        public List<DonationSetting> DonationSettingList { get; set; }
        public List<DonationPayable> DonationPayableList { get; set; }
        public List<DonationCollection> DonationCollectionList { get; set; }     
    }
}
