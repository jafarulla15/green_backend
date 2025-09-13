using Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.EntityModels
{
    public class CharacterReport : BaseModel
    {
        public string CharecterReportNo { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string Description { get; set; }
        public decimal Rating { get; set; }
        public string Decision { get; set; }
        public byte Status { get; set; }
    }
}
