using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeFullDetailsViewModel
    {
        public EmployeeDetailsViewModel Employee { get; set; }
        public EmployeeBasicInfoDetailsViewModel BasicInfo { get; set; }
        public EmployeeAddressViewModel Address { get; set; }
        public List<EmployeeRefPersonDetailsViewModel> RefPersonDetails { get; set; }
        public List<EmployeeEduQualViewModel> EduQual { get; set; }
        public List<EmployeeDocumentsViewModel> Documents { get; set; }
    }
}
