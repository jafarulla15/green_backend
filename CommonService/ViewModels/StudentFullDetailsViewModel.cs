using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
  public  class StudentFullDetailsViewModel
    {
        public StudentDetailsViewModel  studentDetais { get; set; }
        public StudentBasicInfoDetailsViewModel studentBasic { get; set; }
        public StudentAddressDetailsViewModel studentAddress { get; set; }
        public StudentGurdianDetailsViewModel studentGurdian { get; set; }
        public List<StudentPrevEduQualDetailsViewModel> studentPrevEduQual { get; set; }
        //public List<StudentExtEduQualViewModel> studentExtEduQuals { get; set; }
        public List<StudentDocumentViewModel> studentDocument { get; set; }
        public ApplicationProcessDetailsViewModel ApplicationProcess { get; set; }
        public List<StudentPassedHistoryDetailsViewModel> PassedHistory { get; set; }
    }
}
