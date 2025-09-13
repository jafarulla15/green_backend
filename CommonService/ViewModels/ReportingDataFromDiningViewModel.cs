using Common.EntityModels;

namespace Common.ViewModels
{
    public class ReportingDataFromDiningViewModel
    {
        public List<DiningBill> DiningBillList { get; set; }
        public List<DiningBillCollection> DiningBillCollectionList { get; set; }
        public List<DiningBillDetails> DiningBillDetailsList { get; set; }
        public List<DiningBoarder> DiningBoarderList { get; set; }
        public DiningBoarder DiningBoarder { get; set; }
    }
}
