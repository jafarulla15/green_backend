using System;

namespace GreenLeafServiceHelper.ViewModels
{
    public class DesignationViewModel: BaseViewModel
    {
        public string DesignationNo { get; set; }
        public string DesignationName { get; set; }
        public long EmployeeTypeId { get; set; }
        public byte PayScaleGrade { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class DesignationDetailsViewModel: DesignationViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string EmployeeTypeName { get; set; }
        public string PayScaleGradeName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
