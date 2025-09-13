using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class SyndicateMemberViewModel: BaseViewModel
    {
        public string SyndicateMemberNo { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public long ApplyingDesignationId { get; set; }
        public long ApplyingSessionId { get; set; }
        public string MemberName { get; set; }
        public string Name { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string EducationalQualification { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public float? Height { get; set; }
        public string PassportNo { get; set; }
        public string NationalIdNo { get; set; }
    }
    public class SyndicateMemberDetailsViewModel : SyndicateMemberViewModel
    {
        public long?[] Actions { get; set; }
        public string ApplyingSessionName { get; set; }
        public string DateOfBirthString { get; set; }
        public string BloodGroupName { get; set; }
        public string GenderName { get; set; }
        public string ReligionName { get; set; }
        public string NationalityName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public string PersonTypeName { get; set; }
        public string MemberDesignationName { get; set; }
        public EmployeeAddressViewModel MemberAddress { get; set; }
        public List<EmployeeEduQualViewModel> MemberEduQual { get; set; }
    }
    public class AddressModel
    {
        public AddressViewModel PresentAddress { get; set; }
        public AddressViewModel PermanentAddress { get; set; }
    }
}
