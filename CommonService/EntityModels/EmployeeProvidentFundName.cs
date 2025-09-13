using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeProvidentFundName : BaseModel
    {
        public string EmployeeProvidentFundNameNo { get; set; }
        public string ProvidentFundName { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeProvidentFundSetting EmployeeProvidentFundSetting { get; set; }

    }
}
