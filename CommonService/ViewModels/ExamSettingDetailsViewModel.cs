using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ExamSettingDetailsViewModel
    {
        public long Id { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public long ExamSettingId { get; set; }
        public long ClassSubjectId { get; set; }
        public decimal FullMark { get; set; }
        public ExamScheduleAndMark ExamScheduleAndMark { get; set; }
        public byte Status { get; set; }
    }
    public class ExamScheduleAndMark
    {
        public MarkDistribution MarkDetails { get; set; }
        public string Time { get; set; }
    }
}
