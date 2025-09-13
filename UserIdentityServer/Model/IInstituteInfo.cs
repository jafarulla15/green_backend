using System;
using System.Collections.Generic;
using System.Text;

namespace UserIdentityServer.Models
{
    public interface IInstituteInfo
    {
        long InstituteId { get; set; }
        long CampusId { get; set; }
    }
}
