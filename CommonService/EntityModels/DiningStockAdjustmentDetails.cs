using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class DiningStockAdjustmentDetails : PrimaryKeyModel
    {
        public long DiningStockAdjustmentId { get; set; }
        public long ProductId { get; set; }
        [Column(TypeName = "decimal(16,3)")]
        public decimal RemainingQty { get; set; }
        public decimal Rate { get; set; }
        public decimal Price { get; set; }
    }
}
