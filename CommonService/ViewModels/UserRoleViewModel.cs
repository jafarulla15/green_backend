using System;

namespace Common.ViewModels
{
    public class UserRoleViewModel : BaseViewModel
    {
        public string UserRoleNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsRowAction { get; set; }
        public bool IsChecked { get; set; }

    }
    public class UserRoleDetailsViewModel : UserRoleViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
