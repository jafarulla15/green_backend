using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExamNameViewModel: BaseViewModel
    {
        public string ExamNameNo { get; set; }
        public string Name { get; set; }
        public string StatusName { get; set; }
    }
    public class ExamNameDetailsViewModel : ExamNameViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
