using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class EmployeeEduQualViewModel
    {
        public long? EduQualId { get; set; }
        public long? EmployeeId { get; set; }
        public string ExamName { get; set; }
        public string RegistrationNo { get; set; }
        public string RollNo { get; set; }
        public string BordorUniversity { get; set; }
        public string BordorUniversityName { get; set; }
        public string SubjectName { get; set; }
        public string PassingYear { get; set; }
        public byte Result { get; set; }
        public byte? Gpascale { get; set; }
        public string ResultCgpa { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
        public string ResultString { get; set; }
        public string OtherBoardUniversity { get; set; }
    }
}
