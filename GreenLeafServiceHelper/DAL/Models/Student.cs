namespace GreenLeafServiceHelper.Models
{
    public class Student : BaseModel
    {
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
        public byte Status { get; set; }
    }
}
