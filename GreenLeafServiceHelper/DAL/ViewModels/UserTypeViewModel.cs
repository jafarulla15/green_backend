using System;

namespace GreenLeafServiceHelper.ViewModels
{
    public class UserTypeViewModel : BaseViewModel
    {
        public string UserTypeNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsRowAction { get; set; }
        public bool IsChecked { get; set; }

    }
    public class UserTypeDetailsViewModel : UserTypeViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string CapturedByName { get; set; }
        public string UpdatedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
