using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class LibraryMemberViewModel: BaseViewModel
    {
        public string LibraryMemberNo { get; set; }
        public byte BoarderTypeId { get; set; }
        public long LibraryMemberId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string MemberName { get; set; }
    }
    public class LibraryMemberDetailsViewModel: LibraryMemberViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string MemberTypeName { get; set; }
        public string EnrollmentDateString { get; set; }
        public string FathersName { get; set; }
        public string Mobile { get; set; }
        public string ClassName { get; set; }
        public string DesignationName { get; set; }
        public string Address { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class LibraryMemberAddViewModel
    {
        public LibraryMemberDetailsViewModel LibraryMemberDetails { get; set; }
    }
}
