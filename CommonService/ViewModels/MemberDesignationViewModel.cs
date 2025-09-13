using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class MemberDesignationViewModel : BaseViewModel
    {
        public string MemberDesignationNo { get; set; }
        public string DesignationName { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class MemberDesignationDetailsViewModel : MemberDesignationViewModel
    {
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
