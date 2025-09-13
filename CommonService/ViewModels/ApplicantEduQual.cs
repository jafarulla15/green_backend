using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ApplicantEduQual
    {
        public long ClassSettingId { get; set; }
        public string RegistrationNo { get; set; }
        public string RollNo { get; set; }
        public string OtherBoardUniversityName { get; set; }
        public string OthersInstituteName { get; set; }
        public long Board { get; set; }  
        public long InstituteId { get; set; }
        public long? subjectId { get; set; }
        public string PassingYear { get; set; }
        public byte Result { get; set; }
        public decimal ResultInGPA { get; set; }
        public int GPAScale { get; set; }
    }
    public class ApplicantEduQualViewModel : ApplicantEduQual
    {
        public string ClassName { get; set; }
        public string BoardName { get; set; }
        public string InstituteName { get; set; }
        public string subjectName { get; set; }
        public string GpaScaleString { get; set; }
        public string ResultString { get; set; }
    }
}
