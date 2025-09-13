using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
    public class StudentAddressJson
    {
        public long PermanentDistrictId { get; set; }
        public long PermanentUpazilaId { get; set; }
        public long PermanentPostOfficeId { get; set; }
        public string PermanentRoadBlockSector { get; set; }
        public string PermanentPostCode { get; set; }
        public string PermanentVillageHouse { get; set; }

        public long PresentDistrictId { get; set; }
        public long PresentUpazilaId { get; set; }
        public long PresentPostOfficeId { get; set; }
        public string PresentRoadBlockSector { get; set; }
        public string PresentPostCode { get; set; }
        public string PresentVillageHouse { get; set; }

    }
}
