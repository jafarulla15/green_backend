using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class FeeSettingsViewModel: BaseViewModel
    {
        public List<long> ClassSettingsId { get; set; }
        public string ClassName { get; set; }
        public long? FeeId { get; set; }
        public string FeeName { get; set; }
        public byte ApplicableTypeId { get; set; }
        public DateTime? ApplicableForDate { get; set; }
        public string ApplicableTypeName { get; set; }
        public string NotApplicableForWhom { get; set; }
        public decimal FeeAmount { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime? ValidToDate { get; set; }
        public bool IsManage { get; set; }
    }
    public class FeeSettingDetailsViewModel : FeeSettingsViewModel
    {
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public string ValidityString { get; set; }
        public string CapturedByName { get; set; }
        public string CapturedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public string UpdatedDateString { get; set; }
        public bool IsDeletable { get; set; }
        public List<StudentsViewModel> NotApplicableStudents { get; set; }
    }
    public class SearchFeeSettingsViewModel: FeeSettingsViewModel
    {
        public long ClassSettingId { get; set; }
        public long Id { get; set; }
    }
    public class NotApplicableForWhomViewModel
    {
        public long FeeSettingId { get; set; }
        public List<StudentDetailsViewModel> Students { get; set; }
        public bool IsManage { get; set; }
    }
}
