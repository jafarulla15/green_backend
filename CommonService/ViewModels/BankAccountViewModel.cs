using System;

namespace Common.ViewModels
{
    public class BankAccountViewModel:BaseViewModel
    {
        public string BankAccountNo { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string AccountName { get; set; }
        public string AccountNo { get; set; }
        public byte AccountType { get; set; }
        public byte TransectionType { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool OnAction { get; set; }
    }
    public class BankAccountDetailsViewModel: BankAccountViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string AccountTypeName { get; set; }
        public string TransectionTypeName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
