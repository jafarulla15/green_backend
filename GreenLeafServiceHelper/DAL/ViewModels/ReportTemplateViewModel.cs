namespace GreenLeafServiceHelper.ViewModels
{
    public class ReportTemplateViewModel : BaseViewModel
    {
        public string ReportTemplateNo { get; set; }
        public int ReportId { get; set; }
        public string Html { get; set; }
        public string Css { get; set; }
    }
    public class ReportTemplateDetailsViewModel : ReportTemplateViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ReportName { get; set; }
        public string StatusName { get; set; }
    }
}
