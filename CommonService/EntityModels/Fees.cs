using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class Fees : BaseModel
    {
        public string FeesNo { get; set; }
        public string FeeName { get; set; }
        public string Description { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public FeePayable FeePayable { get; set; }
        [NotMapped]
        public FeeCollectionDetails FeeCollectionDetails { get; set; }
        [NotMapped]
        public FeeSetting FeeSetting { get; set; }



    }
}
