using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeTypeViewModel: BaseViewModel
    {
        public string EmployeeTypeNo { get; set; }
        public string Name { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class EmployeeTypeDetailsViewModel : EmployeeTypeViewModel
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
