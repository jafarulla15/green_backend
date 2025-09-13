using Common.EntityModels;

namespace Common.ViewModels
{
    public class UpdateCalssRoutineViewModel
    {
        public List<ClassPeriodDetailsViewModel> ClassPeriods { get; set; }
        public List<UpdateRoutineDetailsData> UpdateRoutineDetailsDatas { get; set; }
    }
    public class UpdateRoutineDetailsData
    {
        public string DaysName { get; set; }
        public int DaysId { get; set; }
        public List<ClassRoutineDetails> ClassRoutineDetails { get; set; }
        public List<ClassSubjectDetailsViewModel> ClassSubjects { get; set; }
        public List<Employee> Employees { get; set; }

    }
}
