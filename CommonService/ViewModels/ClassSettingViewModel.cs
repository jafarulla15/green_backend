using System;

namespace Common.ViewModels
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
        public List<long?> EducationBoardId { get; set; }
        public string Note { get; set; }
        public bool HasCompleteClassRoutine { get; set; }
    }
    public class ClassSettingDetailsViewModel : ClassSettingViewModel
    {
        public string EducationBoardFor { get; set; }
        public string SettingFor { get; set; }
        public string ClassName { get; set; }
        public string ClassGroupName { get; set; }
        public string ClassLevelName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public bool IsEditable { get; set; }
    }
}
