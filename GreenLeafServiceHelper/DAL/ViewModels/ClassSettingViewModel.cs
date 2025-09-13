using System;

namespace GreenLeafServiceHelper.ViewModels
{
    public class ClassSettingViewModel : BaseViewModel
    {
        public string ClassSettingNo { get; set; }
        public int ClassNo { get; set; }
        public long ClassNameId { get; set; }
        public int Sequence { get; set; }
        public long ClassSettingId { get; set; }
        public byte ClassLevelId { get; set; }
        public long ClassGroupId { get; set; }
        public string ClassKey { get; set; }
        public bool Admissible { get; set; }
        public bool IsPrevEduQual { get; set; }
        public string Note { get; set; }
        public bool HasCompleteClassRoutine { get; set; }
    }
    public class ClassSettingDetailsViewModel : ClassSettingViewModel
    {
        public string SettingFor { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ClassName { get; set; }
        public string ClassGroupName { get; set; }
        public string CreatedByName { get; set; }
        public string ClassLevelName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public bool IsEditable { get; set; }
    }
    public class ClassExamineAssignViewModel : ClassSettingDetailsViewModel
    {
        public long ExamineSettingDetailsId { get; set; }
        public bool IsComplete { get; set; }
    }
}
