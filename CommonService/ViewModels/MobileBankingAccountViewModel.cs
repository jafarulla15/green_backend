using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class MobileBankingAccountViewModel: BaseViewModel
    {
        public string MobileBankingAccountNo { get; set; }
        public string MobileBankingAccName { get; set; }
        public string MobileBankingMobileNo { get; set; }
        public byte MobileBankingType { get; set; }
        public byte MobileBankingAccType { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool OnAction { get; set; }
    }
    public class MobileBankingAccountDetailsViewModel: MobileBankingAccountViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string MobileBankingTypeName { get; set; }
        public string MobileBankingAccTypeName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
