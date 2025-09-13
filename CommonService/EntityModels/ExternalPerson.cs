using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ExternalPerson : BaseModel
    {
        public string ExternalPersonNo { get; set; }
        public string ExternalPersonName { get; set; }
        public string FathersName { get; set; }
        public string MobileNo { get; set; }
        public string EmailNo { get; set; }
        public long RelationshipId { get; set; }
        public string Address { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public ExternalTransfer ExternalTransfer { get; set; }
    }
}
