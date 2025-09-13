using System;

namespace Common.ViewModels
{
    public class BookCategoryViewModel: BaseViewModel
    {
        public string BookCategoryNo { get; set; }
        public string CategoryName { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class BookCategoryDetailsViewModel: BookCategoryViewModel
    {
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
    }
}
