using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class FixedExpensePayableViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string FixedExpensePayableNo { get; set; }
        public string ExpenseHeadName { get; set; }
        public string PayableTypeName { get; set; }
        public long FixedExpenseSettingId { get; set; }
        public string ServiceProviderName { get; set; }
        public decimal ExpenseAmount { get; set; }
        public DateTime ApplicableDate { get; set; }
        public string ApplicableDateString { get; set; }
        public byte Status { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
    }
}
