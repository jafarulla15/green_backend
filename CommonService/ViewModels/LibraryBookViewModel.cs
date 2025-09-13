using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class LibraryBookViewModel: BaseViewModel
    {
        public string LibraryBookNo { get; set; }
        public string BookISBN { get; set; }
        public string BookTitle { get; set; }
        public long BookCategoryId { get; set; }
        public string BookSubject { get; set; }
        public LibraryBookInfoModel BookInformation { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string PurchaseSource { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class LibraryBookInfoModel
    {
        public string BookAuthor { get; set; }
        //public List<string> BookAuthor { get; set; }
        public string BookEdition { get; set; }
        public string BookPublication { get; set; }
        public int PageCount { get; set; }
        public string Copyright { get; set; }
        public decimal BookPrice { get; set; }
        public string BookURL { get; set; }
        public int BookCopy { get; set; }
        public string BookCopyId { get; set; }
    }
    public class LibraryBookDetailsViewModel : LibraryBookViewModel
    {
        public string AuthorName { get; set; }
        public string PurchasedDateString { get; set; }
        public string BookCategoryName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public List<BookCopyDetailsModel> BookCopyDetials { get; set; }
    }
    public class BookCopyDetailsModel
    {
        public string Id { get; set; }
        public string BookNo { get; set; }
    }
}
