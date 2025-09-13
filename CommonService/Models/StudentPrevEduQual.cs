using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
    public class StudentPrevEduQualJson
    {
        public long? ClassSettingId { get; set; }
        public string ClassRole { get; set; }
        public string RegistrationNo { get; set; }
        public long? PrevEducQualBoardId { get; set; }
        public string OtherBoardUniversityName { get; set; }
        public long? PrevInstituteId { get; set; }
        public string OthersInstituteName { get; set; }
        public long? SubjectId { get; set; }
        public string PassingYear { get; set; }
        public byte? Result { get; set; }
        public decimal? ResultGpa { get; set; }
        public int? Gpascale { get; set; }
    }
}
