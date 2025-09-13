using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ClassNameViewModel: BaseViewModel
    {
        public string ClassNameNo { get; set; }
        public string Name { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class ClassNameDetailsViewModel: ClassNameViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
