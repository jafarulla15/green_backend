using Common.Models;

namespace Common.EntityModels
{
    public partial class Division : PrimaryKeyModel
    {
        public long CountryId { get; set; }
        public string DivisionName { get; set; }
        public byte Status { get; set; }
    }
}
