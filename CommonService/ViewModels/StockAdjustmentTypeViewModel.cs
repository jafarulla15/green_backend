namespace Common.ViewModels
{
    public class StockAdjustmentTypeViewModel : BaseViewModel
    {
        public string StockAdjustmentTypeNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class StockAdjustmentTypeDetailsViewModel : StockAdjustmentTypeViewModel
    {
        public string StatusName { get; set; }
    }
}
