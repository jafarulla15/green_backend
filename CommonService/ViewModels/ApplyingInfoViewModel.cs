using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class ApplyingInfoViewModel
    {
        public long InstituteId { get; set; }
        public string otherBoardUniversityName { get; set; }
        public long CampusId { get; set; }
        public long AcademicYearId { get; set; }
        public long ClassSettingId { get; set; }
        public byte ClassLevel { get; set; }
        public long GroupId { get; set; }
        //public long? SubjectId { get; set; }
        public long? ShiftId { get; set; }
    }
}
