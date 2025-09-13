using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
  public  class StudentPrevEduQualViewModel
    {
        public long? PrevEduQualId { get; set; }
        public long StudentId { get; set; }
        public long ClassSettingId { get; set; }
        public string ClassRole { get; set; }
        public string RegistrationNo { get; set; }
        public long PrevEducQualBoardId { get; set; }
        public long? PrevInstituteId { get; set; }
        public string OtherBoardUniversityName { get; set; }
        public string OthersInstituteName { get; set; }
        public long SubjectId { get; set; }
        public string PassingYear { get; set; }
        public byte? Result { get; set; }
        public decimal? ResultGpa { get; set; }
        public int? Gpascale { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedBy { get; set; }
        public byte? Status { get; set; }
    }
    public class StudentPrevEduQualDetailsViewModel: StudentPrevEduQualViewModel
    {
        public string ClassName { get; set; }
        public string PrevEducQualBoardName { get; set; }
        public string PrevInstituteName { get; set; }
        public string SubjectName { get; set; }
    }
}
