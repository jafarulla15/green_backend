namespace Common.ViewModels
{
    public class ClassRoutineViewModel : BaseViewModel
    {
        public string ClassRoutineNo { get; set; }
        public long ShiftId { get; set; }
        public long AcademicYearId { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Note { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public bool IsRowAction { get; set; }
    }
    public class ClassRoutineDetailsForPublishViewModel : ClassRoutineViewModel
    {

        public string StatusName { get; set; }
        public string AcademicYearName { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string ShiftName { get; set; }
        public string ValidFormString { get; set; }
        public string ValidToString { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedDateString { get; set; }
        public string UpdatedDateString { get; set; }
        public string UpdatedByName { get; set; }
        public bool IsDeletable { get; set; }
    }
    public class ClassRoutineDetailsUpdateViewModel
    {
        public ClassRoutineDetailsUpdateViewModel()
        {
            ClassNameWithRoutineDetails = new List<ClassNameWithRoutineDetails>();
        }
        public string CampusName { get; set; }
        public string InstituteName { get; set; }
        public string AcademicYearName { get; set; }
        public string InstituteLogoImage { get; set; }
        public List<ClassPeriodViewModel> ClassPeriod { get; set; }
        //public List<ValueAndId> DaysName { get; set; }
        public List<ClassNameWithRoutineDetails> ClassNameWithRoutineDetails { get; set; }
    }
    //public class ClassDaysRoutineDetails
    //{
    //    public ClassDaysRoutineDetails()
    //    {
    //        ClassNameWithRoutineDetails = new List<ClassNameWithRoutineDetails>();
    //    }
    //    public List<ClassNameWithRoutineDetails> ClassNameWithRoutineDetails { get; set; }
    //}
    public class ClassNameWithRoutineDetails
    {
        public ClassNameWithRoutineDetails()
        {
            ClassRoutineInADays = new List<ClassRoutineInADay>();
        }
        public string ClassNames { get; set; }
        public List<ClassRoutineInADay> ClassRoutineInADays { get; set; }
    }
    public class ClassRoutineInADay
    {
        public ClassRoutineInADay()
        {
            EntireClassInClassRoutineViewModels = new List<EntireClassInClassRoutineDetailsViewModel>();
        }
        public string DaysName { get; set; }
        public List<EntireClassInClassRoutineDetailsViewModel> EntireClassInClassRoutineViewModels { get; set; }
    }
}
