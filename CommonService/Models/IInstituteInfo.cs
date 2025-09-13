using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
    public interface IInstituteInfo
    {
        long InstituteId { get; set; }
        long CampusId { get; set; }
    }
}
