using GreenLeafServiceHelper.Models;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class DistrictPostOffice : PrimaryKeyModel
    {
        public int UpazilaId { get; set; }
        public string PostOfficeName { get; set; }
        public string PostCode { get; set; }
        public byte? Status { get; set; }
    }
}
