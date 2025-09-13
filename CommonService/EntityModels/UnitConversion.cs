using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class UnitConversion : BaseModel
    {
        public string UnitConversionNo { get; set; }
        public long LeftUnitId { get; set; }
        public long RightUnitId { get; set; }
        public decimal LeftAmount { get; set; }
        [Column(TypeName = "decimal(18,4)")]
        public decimal RightAmount { get; set; }
        public byte Status { get; set; }
    }
}
