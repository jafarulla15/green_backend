using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Models
{
    public class TableDataOptions
    {
        public int Take { get; set; }
        public int Skip { get; set; }
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public string FilterColumnName { get; set; }
        public string ReferenceTableName { get; set; }
        public string ReferenceColumnName { get; set; }
        public Object FilterColumnValue { get; set; }
        public DateTime? FormDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool HasValue { get; set; }
    }
}
