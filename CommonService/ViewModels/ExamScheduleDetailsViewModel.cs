using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExamScheduleDetailsViewModel: ExamScheduleViewModel
    {
        public string ClassName { get; set; }
        public string ExamName { get; set; }
        public string ApplicableTypeName { get; set; }
        public string YearName { get; set; }
       
        public string StatusName { get; set; }
        public bool? IsDeletable { get; set; }
        public List<SubjectWiseExamScheduleModel> SubjectWiseExamSchedule { get; set; }
    }
    public class SubjectWiseExamScheduleModel
    {
        public byte SubjectStatus { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectNo { get; set; }
        public string ExamSubjectName { get; set; }
        public string ExamDateString { get; set; }
        public string ExamStartTimeString { get; set; }
        public string ExamEndTimeString { get; set; }
        public string SubjectStatusName { get; set; }
    }
}
