using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DonationPayableDetailsViewModel
    {
        public long? Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string DonationPayableNo { get; set; }
        public long DonorId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public long DonationSettingId { get; set; }
        public byte DonationTypeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime AppliedDate { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string DonationTypeName { get; set; }
        public string AppliedDateString { get; set; }
        public string ApplicableTypeName { get; set; }
        public string DonorName { get; set; }
        public string StatusName { get; set; }
        public byte Status { get; set; }
    }
}
