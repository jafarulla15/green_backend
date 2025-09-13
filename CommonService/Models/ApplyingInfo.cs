using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
   public class ApplyingInfo
    {
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public long AcademicYearId { get; set; }
        public long ClassSettingId { get; set; }
        public long GroupId { get; set; }
        public byte ClassLevelId { get; set; }
        public long? ShiftId { get; set; }
        public string ClassRoll { get; set; }
    }
}
