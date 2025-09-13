using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class DonationDistributionDetailsViewModel
    {
        public long? Id { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public long? DonationDistributionId { get; set; }
        public int AllocationId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
        public byte? Status { get; set; }
    }
}
