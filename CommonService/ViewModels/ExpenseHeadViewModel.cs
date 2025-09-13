using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExpenseHeadViewModel: BaseViewModel
    {
        public string ExpenseHeadNo { get; set; }
        public byte? ExpenseTypeId { get; set; }
        public long? ParentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class ExpenseHeadDetailsViewModel : ExpenseHeadViewModel
    {
        public string ParentHeadName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ExpenseTypeName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
    }
}
