using System;

namespace GreenLeafServiceHelper.ViewModels
{
    public class MessagePurchaseViewModel: BaseViewModel
    {
        public string MessagePurchaseNo { get; set; }
        public int PurchasedMessage { get; set; }
        public decimal Rate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class MessagePurchaseDetailsViewModel : MessagePurchaseViewModel
    {
        public decimal Amount{ get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
    }
}
