using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class ClassName : BaseModel
    {
        public string ClassNameNo { get; set; }
        public string Name { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public ClassSetting ClassSetting { get; set; }
    }
}
