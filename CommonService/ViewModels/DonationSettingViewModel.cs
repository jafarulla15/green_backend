using System;

namespace Common.ViewModels
{
    public class DonationSettingViewModel: BaseViewModel
    {
        public long? DonateSettingId { get; set; }
        public string DonationSettingNo { get; set; }
        public long DonorId { get; set; }
        public long DonationHeadId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal DonationAmount { get; set; }
        public byte DonationTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CaptureDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class DonationSettingDetailsViewModel: DonationSettingViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string FromToDateString { get; set; }
        public string FromDateString { get; set; }
        public string ToDateString { get; set; }
        public string CapturedByName { get; set; }
        public string CaptureDateString { get; set; }
        public string ModifiedByName { get; set; }
        public string ModifiedDateString { get; set; }
        public string DonorName { get; set; }
        public string DonationHeadName { get; set; }
        public string ApplicableTypeName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
