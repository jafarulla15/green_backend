namespace Common.ViewModels
{
    public class CategoryViewModel : BaseViewModel
    {
        public long ParentId { get; set; }
        public string CategoryNo { get; set; }
        public int Priority { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string IconImage { get; set; }
        public string PhotoImage { get; set; }
    }
    public class CategoryDetailsViewModel : CategoryViewModel
    {
        public string PriorityString { get; set; }
        public string DisplayName { get; set; }
        public string CreatedByName { get; set; }
        public string ModifiedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string ModifiedDateString { get; set; }
        public string StatusName { get; set; }
    }
    public class ProductSearchViewModel
    {
        public long ProductItemId { get; set; }
        public string ProductName { get; set; }
    }
}
