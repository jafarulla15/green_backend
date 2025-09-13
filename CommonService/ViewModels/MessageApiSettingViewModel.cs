using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class MessageApiSettingViewModel: BaseViewModel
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
    //public class InstituteAndCampusViewModel
    //{
    //    public long InstituteId { get; set; }
    //    public long CampusId { get; set; }
    //    public string MessageFor { get; set; }
    //    public string InstituteName { get; set; }
    //    public string CampusName { get; set; }
    //    public string StatusName { get; set; }
    //}
}
