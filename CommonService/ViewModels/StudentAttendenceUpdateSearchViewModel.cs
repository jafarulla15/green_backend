using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class StudentAttendenceUpdateSearchViewModel
    {
        public int PeriodId { get; set; }
        public long ShiftSectionId { get; set; }
        public byte ClassId { get; set; }
        public long TeacherId { get; set; }
        public DateTime Date { get; set; }
    }
}
