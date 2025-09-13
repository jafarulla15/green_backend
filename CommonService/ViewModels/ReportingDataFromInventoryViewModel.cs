using Common.EntityModels;

namespace Common.ViewModels
{
    public class ReportingDataFromInventoryViewModel
    {
        public List<InventorySales> InventorySalesList { get; set; }
        public List<InventoryCollection> InventoryCollectionList { get; set; }
    }
}
