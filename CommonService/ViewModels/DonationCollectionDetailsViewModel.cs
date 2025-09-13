using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DonationCollectionDetailsViewModel
    {
        public long? DonationCollectionDetailsId { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long? DonationCollectionId { get; set; }
        public long DonationSettingId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
        public byte? Status { get; set; }
    }
}
