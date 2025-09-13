using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class District : PrimaryKeyModel
    {
        public int DivisionId { get; set; }
        public string DistrictName { get; set; }
        public int? CountryId { get; set; }
        public byte Status { get; set; }
    }
}
