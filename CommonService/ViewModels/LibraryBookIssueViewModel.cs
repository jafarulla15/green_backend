using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class LibraryBookIssueViewModel: BaseViewModel
    {
        public string LibraryBookIssueNo { get; set; }
        public long IssuedTo { get; set; }
        public DateTime IssuedDate { get; set; }
        public string IssuedBookInfo { get; set; }
        public List<IssueBookInfoModel> IssuedBookInformation { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
    public class IssueBookInfoModel
    {
        public string IssueBookId { get; set; }
        public DateTime DueDateTime { get; set; }
    }
    public class LibraryBookIssueDetailsViewModel: LibraryBookIssueViewModel
    {
        public string IssuedToName { get; set; }
        public string IssuedDateString { get; set; }
        public string BookName { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public string StatusName { get; set; }
        public List<IssueBookInfoDetailsModel> IssueBookInfoDetails { get; set; }
    }
    public class LibraryMemberDetialsModel
    {
        public long Id { get; set; }
        public string MemberName { get; set; }
        public byte MemberTypeId { get; set; }
    }
    public class IssueBookInfoDetailsModel
    {
        public string BookName { get; set; }
        public string BookISBN { get; set; }
        public string IssueBookId { get; set; }
        public string DueDateTimeString { get; set; }
    }
    public class IssueBookAddDataModel
    {
        public long Id { get; set; }
        public string BookNo { get; set; }
        public string BookISBN { get; set; }
        public string BookTitle { get; set; }
        public string IssueBookId { get; set; }
    }
}
