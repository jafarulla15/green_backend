using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public class ReportTemplate : BaseModel
    {
        public string ReportTemplateNo { get; set; }
        public int ReportId { get; set; }
        public string Html { get; set; }
        public string Css { get; set; }
        public byte Status { get; set; }
    }
}
