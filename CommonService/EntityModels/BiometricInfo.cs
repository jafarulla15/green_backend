using Common.Models;

namespace Common.EntityModels
{
    public partial class BiometricInfo : BaseModel
    {
        public string BiometricInfoNo { get; set; }
        public byte PersonTypeId { get; set; }
        public long PersonId { get; set; }
        public string PersonName { get; set; }
        public string Password { get; set; }     
        public string CardNumber { get; set; }
        public byte Status { get; set; }
    }
}
