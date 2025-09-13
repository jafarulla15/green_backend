using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class MonthlyIncome : BaseModel
    {
        public string MonthlyIncomeNo { get; set; }
        public decimal IncomeFromRange { get; set; }
        public decimal IncomeToRange { get; set; }
        public byte Status { get; set; }
    }
}
