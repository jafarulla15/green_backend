using Common.Models;

namespace Common.EntityModels
{
    public partial class InitialValueDetails : PrimaryKeyModel
    {
        public long InitialValueId { get; set; }
        public long PersonId { get; set; }
        public string PersonType { get; set; }
        public string PersonName { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? RecieveAmount { get; set; }
        public string DocumentName { get; set; }
    }
}
