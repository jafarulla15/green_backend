using Common.EntityModels;
using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class ApplicantDetailsViewModel: ApplicantsViewModel
    {
        public ApplyingInfoDetailsViewModel ApplyingInfoDetails { get; set; }
        public ApplicantBasicInfoDetailsViewModel ApplicantBasicInfo { get; set; }
        public ApplicantGurdianInfoDetailsViewModel ApplicantGurdianInfo { get; set; }
        public ApplicantAddressDetailsViewModel ApplicantAddressInfo { get; set; }
        public List<ApplicantEduQualViewModel> ApplicantEduQuals { get; set; }
        public string DraftedByName { get; set; }
        public string DraftedDateString { get; set; }
        public string LatestStudentDateString { get; set; }
        public string StatusName { get; set; }
        public string History { get; set; }
    }
    public class ApplicantTableDataViewModel: ApplicantsViewModel
    {
        public string StatusName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public long ClassSettingId { get; set; }
        public string FatherName { get; set; }
        public string ClassName { get; set; }
        public bool IsDeletable { get; set; }
        public long?[] Actions { get; set; }
    }
    public class ApplicantSearchViewModel
    {
        public Student Applicant { get; set; }
        public string StudentGurdian { get; set; }
    }
}
