using Common.EntityModels;
namespace Common.ViewModels
{
    public class AddSalesModel
    {
        public InventorySales InventorySales { get; set; }
        public List<SalesItem> SalesItems { get; set; }
        //public Transportation Transportation { get; set; }
        //public LaborCost LaborCost { get; set; }
        public VATCollection VATCollection { get; set; }
        //public DiscountAmount Discount { get; set; }
        //public WarehouseManagement WarehouseManagement { get; set; }
    }
}
