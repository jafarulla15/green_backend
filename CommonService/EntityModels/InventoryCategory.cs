using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class InventoryCategory : BaseModel
    {
        public string InventoryCategoryNo { get; set; }
        public string Name { get; set; }
        public long ParentId { get; set; }
        public int Priority { get; set; }
        public string IconImage { get; set; }
        public string PhotoImage { get; set; }
        public string Description { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public InventoryProduct InventoryProduct { get; set; }
    }
}
