using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class MobileBankingAccount : BaseModel
    {
        public string MobileBankingAccountNo { get; set; }
        public string MobileBankingAccName { get; set; }
        public string MobileBankingMobileNo { get; set; }
        public byte MobileBankingType { get; set; }
        public byte MobileBankingAccType { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public MobileBankingTransfer MobileBankingTransfer { get; set; }
    }
}
