using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class DiningBoarder : BaseModel
    {
        public string DiningBoarderNo { get; set; }
        public byte PersonTypeId { get; set; }
        public long? PersonId { get; set; }
        public string BoarderName { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public DiningBillDetails DiningBillDetails { get; set; }
        [NotMapped]
        public DiningBillCollection DiningBillCollection { get; set; }

    }
}
