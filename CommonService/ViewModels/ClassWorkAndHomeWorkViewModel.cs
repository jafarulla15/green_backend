using System;

namespace Common.ViewModels
{
    public class ClassWorkAndHomeWorkViewModel: BaseViewModel
    {
        public string ClassWorkAndHomeWorkNo { get; set; }
        public DateTime ClassDate { get; set; }
        public long ClassRoutineDetailsId { get; set; }
        public string ClassWorkTopics { get; set; }
        public string HomeWorkTopics { get; set; }
        public string Note { get; set; }
    }
    public class ClassWorkAndHomeWorkDetailsViewModel : ClassWorkAndHomeWorkViewModel
    {
        public string ClassName { get; set; }
        public string ClassSubjectName { get; set; }
        public string ClassDateString { get; set; }
        public string TeacherName { get; set; }
        public string StatusName { get; set; }
        public string DayName { get; set; }
        public string ClassPeriodName { get; set; }
        public bool IsDeletable { get; set; }
        public string InstituteName { get; set; }
    }
    public class ClassWorkAndHomeWorkAddDataModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string DayName { get; set; }
    }
}
