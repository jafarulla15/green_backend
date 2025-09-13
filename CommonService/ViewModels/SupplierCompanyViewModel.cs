using System;

namespace Common.ViewModels
{
    public class SupplierCompanyViewModel: BaseViewModel
    {
        public string CompanyName { get; set; }
        public string OwnerName { get; set; }
        public string SupplierCompanyNo { get; set; }
        public string TradeLicenseNo { get; set; }
        public string Phone { get; set; }
        public string ContactPersonName { get; set; }
        public string ContactPersonMobile { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public long CapturedBy { get; set; }
        public DateTime CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class SupplierCompanyDetailsViewModel : SupplierCompanyViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
        public decimal? Balance { get; set; }
    }
    public class SupplierInfoViewModel
    {
        public long SupplierId { get; set; }
        public string SupplierName { get; set; }
    }
}
