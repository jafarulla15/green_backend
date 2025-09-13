namespace GreenLeafServiceHelper.ViewModels
{
    public class MessageApiSettingViewModel : BaseViewModel
    {
        public string MessageApiSettingNo { get; set; }
        public string ApiToken { get; set; }
        public string Sid { get; set; }
        public int RemainingQty { get; set; }
    }
    public class MessageApiSettingDetailsViewModel : MessageApiSettingViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
    }
}
