using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class InventoryProduct : BaseModel
    {
        public string InventoryProductNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long CategoryId { get; set; }
        public string Unit { get; set; }
        public bool IsIntegerUnit { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public InventoryProductItem ProductItem { get; set; }
    }
}
