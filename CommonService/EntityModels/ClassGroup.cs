using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class ClassGroup : BaseModel
    {
        public string ClassGroupNo { get; set; }
        public string GroupName { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public ClassSetting ClassSetting { get; set; }
        //[NotMapped]
        //public ApplyingInfo ApplyingInfo { get; set; }
    }
}
