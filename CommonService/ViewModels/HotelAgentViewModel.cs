namespace Common.ViewModels
{
    public class HotelAgentViewModel : BaseViewModel
    {
        public string HotelAgentNo { get; set; }
        public string AgentName { get; set; }
        public string NIDNumber { get; set; }
        public string PassportNumber { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Fax { get; set; }
        public long ProfessionId { get; set; }
        public string Address { get; set; }
    }
    public class HotelAgentDetailsViewModel : HotelAgentViewModel
    {
        public string ProfessionName { get; set; }
        public string StatusName { get; set; }
    }
}
