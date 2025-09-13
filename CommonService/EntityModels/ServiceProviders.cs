using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class ServiceProviders : BaseModel
    {
        public string ServiceProvidersNo { get; set; }
        public string ServiceProviderName { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string EmailNo { get; set; }
        public string BusinessInformation { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public FixedExpense FixedExpense { get; set; }
        [NotMapped]
        public FixedExpensePayable FixedExpensePayable { get; set; }
        [NotMapped]
        public FixedExpenseSetting FixedExpenseSetting { get; set; }
    }
}
