namespace Common.ViewModels
{
    public class InventoryCategoryViewModel : BaseViewModel
    {
        public string InventoryCategoryNo { get; set; }
        public string Name { get; set; }
        public long ParentId { get; set; }
        public int Priority { get; set; }
        public string IconImage { get; set; }
        public string PhotoImage { get; set; }
        public string Description { get; set; }
    }
    public class InventoryCategoryDetailsViewModel : InventoryCategoryViewModel
    {
        public string PriorityString { get; set; }
        public string DisplayName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
