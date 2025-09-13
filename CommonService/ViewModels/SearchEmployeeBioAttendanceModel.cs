using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.ViewModels
{
    public class SearchEmployeeBioAttendanceModel
    {
        public long Id { get; set; }
        public long DeviceId { get; set; }
        public DateTime BillOfMonth { get; set; }    
    }
}
