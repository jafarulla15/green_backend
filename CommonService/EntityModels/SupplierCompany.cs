using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class SupplierCompany : BaseModel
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
        public byte Status { get; set; }

        [NotMapped]
        public ExternalTransfer ExternalTransfer { get; set; }
    }
}
