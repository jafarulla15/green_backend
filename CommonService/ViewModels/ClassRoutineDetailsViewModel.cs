using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ClassRoutineDetailsViewModel
    {
        public long Id { get; set; }
        public long ClassRoutineId { get; set; }
        public long ClassNameId { get; set; }
        public long ClassSubjectId { get; set; }
        public long SubjectTeacherId { get; set; }
        public byte ClassDayId { get; set; }
        public long ClassPeriodId { get; set; }
        public byte Status { get; set; }
        public byte PeriodSequence { get; set; }
    }
}
