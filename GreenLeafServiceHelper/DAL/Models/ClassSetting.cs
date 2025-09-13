namespace GreenLeafServiceHelper.Models
{
    public partial class ClassSetting : BaseModel
    {
        public string ClassSettingNo { get; set; }
        public byte ClassLevelId { get; set; }
        public long ClassGroupId { get; set; }
        public long ClassNameId { get; set; }
        public string ClassKey { get; set; }
        public int Sequence { get; set; }
        public bool Admissible { get; set; }
        public bool IsPrevEduQual { get; set; }
        public string Note { get; set; }
        public byte Status { get; set; }
    }
}
