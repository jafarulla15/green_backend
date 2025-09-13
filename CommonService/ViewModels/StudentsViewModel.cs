namespace Common.ViewModels
{
    public class StudentsViewModel : BaseViewModel
    {
        public long? StudentId { get; set; }
        public string ApplicantNo { get; set; }
        public string StudentNo { get; set; }
        public string ApplyingInfo { get; set; }
        //for filter data in list
        public long AcademicYearId { get; set; }
        public long ClassSettingId { get; set; }
        public string ClassRoll { get; set; }
        public string StudentName { get; set; }
        public string BasicInfo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string GardianInfo { get; set; }
        public string EducationalQualification { get; set; }
        public string ExtraQualification { get; set; }
        public string Address { get; set; }
        public DateTime LatestStudentDate { get; set; }
        public string StudentHistory { get; set; }
        public string ActionReason { get; set; }
        public DateTime ActionDate { get; set; }
        public string FatherName { get; set; }
        public string ClassName { get; set; }
        public bool IsPassInSameAcademicYear { get; set; }
    }
    public class StudentHistoryViewModel
    {
        //public string Rejected { get; set; }
        //public string Terminated { get; set; }
        public List<StudentPassedHistoryViewModel> Passed { get; set; }
        //public string Transfered { get; set; }
        //public string Expelled { get; set; }
    }
    public class StudentPassedHistoryViewModel
    {
        public long AcademicYearId { get; set; }
        public long ClassSettingId { get; set; }
        public string ClassRoll { get; set; }
        public string Reason { get; set; }
        public DateTime PrevStudentDate { get; set; }
    }
    public class StudentPassedHistoryDetailsViewModel
    {
        public string AcademicYearName { get; set; }
        public string ClassName { get; set; }
        public string ClassRoll { get; set; }
        public string Reason { get; set; }
        public string PrevStudentDateString { get; set; }
    }
    public class StudentDetailsViewModel : StudentsViewModel
    {
        public long? ShiftId { get; set; }
        public long? GroupsId { get; set; }
        public byte ClassLevelId { get; set; }
        public string ClassLevelName { get; set; }
        public string ShiftSectionName { get; set; }
        public string GroupName { get; set; }
        public string SessionName { get; set; }
        public DateTime? StudentDate { get; set; }
        public string InstituteName { get; set; }
        public string CampusName { get; set; }
        public string StatusName { get; set; }
        public bool IsDeletable { get; set; }
        public string CalssGroupName { get; set; }
        public string StudentByName { get; set; }
        public string StudentDateString { get; set; }
        public decimal FeeAmount { get; set; }
        public bool IsChecked { get; set; }
        public string LatestStudentDateString { get; set; }
        public string AcademicYearName { get; set; }
    }
}
