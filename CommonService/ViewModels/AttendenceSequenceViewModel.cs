using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ViewModels
{
    public class AttendenceSequenceViewModel
    {
        public byte Id { get; set; }
        public long? InstituteId { get; set; }
        public long? CampusId { get; set; }
        public string Name { get; set; }
        public string Sequence { get; set; }
        public int NumberOfPersonInSequence { get; set; }
        public long? CapturedBy { get; set; }
        public DateTime? CapturedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public byte? Status { get; set; }
    }
}
