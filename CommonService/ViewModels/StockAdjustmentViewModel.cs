namespace Common.ViewModels
{
    public class StockAdjustmentViewModel : BaseViewModel
    {
        public string StockAdjustmentNo { get; set; }
        public long AdjustmentType { get; set; }
        public DateTime AdjustmentDate { get; set; }
        public string Note { get; set; }
    }
    public class StockAdjustmentDetailsViewModel : StockAdjustmentViewModel
    {
        public string AdjustmentTypeName { get; set; }
        public string AdjustmentDateString { get; set; }
        public string StatusName { get; set; }
    }
}
