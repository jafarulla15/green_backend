namespace Common.ViewModels
{
    public class UnitConversionViewModel : BaseViewModel
    {
        public string UnitConversionNo { get; set; }
        public long LeftUnitId { get; set; }
        public long RightUnitId { get; set; }
        public decimal LeftAmount { get; set; }
        public decimal RightAmount { get; set; }
    }
    public class UnitConversionDetailsViewModel : UnitConversionViewModel
    {
        public string LeftSide { get; set; }
        public string RightSide { get; set; }
        public string StatusName { get; set; }
        public string UnitName { get; set; }
    }
}
