using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ViewModels
{
    public class ExcelAttendanceLogViewModel
    {
        public long AttendantId { get; set; }
        public List<ExcelAttendanceModel> Attendance { get; set; }
    }
    public class ExcelAttendanceModel
    {
        public DateTime Date { get; set; }
        public DateTime? InTime { get; set; }
        public DateTime? OutTime { get; set; }
    }
}
