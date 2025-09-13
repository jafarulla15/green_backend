namespace Common.ViewModels
{
    public class FeePayableViewModel : BaseViewModel
    {
        public long StudentId { get; set; }
        public string FeePayableNo { get; set; }
        public long FeeId { get; set; }
        public long FeeSettingId { get; set; }
        public int ApplicableTypeId { get; set; }
        public decimal FeeAmount { get; set; }
        public string Note { get; set; }
        public DateTime ApplicableFor { get; set; }
        public DateTime AppliedDate { get; set; }
        public string PayableFeeNo { get; set; }
        public DateTime ApplicableDate { get; set; }
        public decimal? PayableAmount { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class FeePayableDetailsViewModel : FeePayableViewModel
    {
        public string StudentNo { get; set; }
        public string FeeName { get; set; }
        public string AppliedDateString { get; set; }
        public string ApplicableDateString { get; set; }
        public string ApplicableTypeName { get; set; }
        public string StudentName { get; set; }
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ClassName { get; set; }
        public List<StudentDetailsViewModel> StudentDetails { get; set; }
    }
}
