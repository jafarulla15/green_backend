using System;
using System.Collections.Generic;
using System.Text;

namespace GreenLeafServiceHelper.ViewModels
{
    public class MessageSettingViewModel
    {
        public string Table { get; set; }
        public List<string> SendToWhom { get; set; }
        public string Message { get; set; }
    }
    public class MessageSettingDetailsViewModel
    {
        public long Id { get; set; }
        public int NumberOfTable { get; set; }
        public int NumberOfAction { get; set; }
        public string MessageSettingNo { get; set; }
        public string CampusName { get; set; }
        public long CampusId { get; set; }
        public byte Status { get; set; }
        public string StatusName { get; set; }
    }
}
