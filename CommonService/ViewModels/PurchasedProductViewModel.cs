using System;

namespace Common.ViewModels
{
    public class PurchasedProductViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string PurchasedProductNo { get; set; }
        public string ProductName { get; set; }
        public string Manufacturer { get; set; }
        public string ProductAttribute { get; set; }
        public long CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
    public class PurchasedProductDetailsViewModel: PurchasedProductViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
    }
}
