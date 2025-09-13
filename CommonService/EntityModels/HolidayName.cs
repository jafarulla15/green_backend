using Common.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class HolidayName : BaseModel
    {
        public string HolidayNameNo { get; set; }
        public string Name { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public HolidaySetting HolidaySetting { get; set; }
    }
}
