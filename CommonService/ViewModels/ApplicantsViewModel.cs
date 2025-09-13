using System;

namespace Common.ViewModels
{
    public class ApplicantsViewModel
    {
        public long Id { get; set; }
        public string ApplicantNo { get; set; }
        public long InstituteId { get; set; }
        public long? CampusId { get; set; }
        public DateTime LatestStudentDate { get; set; }
        public string ApplyingInfo { get; set; }
        public string StudentName { get; set; }
        public string BasicInfo { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public string GardianInfo { get; set; }
        public string EducationalQualification { get; set; }
        public string ExtraQualification { get; set; }
        public string Address { get; set; }
        public long? DraftedBy { get; set; }
        public byte? Status { get; set; }
        public string ActionName { get; set; }
    }
}
