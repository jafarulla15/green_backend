namespace Common.ViewModels
{
    public class UnitViewModel : BaseViewModel
    {
        public string UnitNo { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte UnitTypeId { get; set; }
        public bool? IsInteger { get; set; }
    }
    public class UnitDetailsViewModel : UnitViewModel
    {
        public string StatusName { get; set; }
        public string IsIntegerString { get; set; }
    }
}
