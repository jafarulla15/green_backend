using Common.Models;

namespace Common.EntityModels
{
    public class Visitors : BaseModel
    {
        public string VisitorsNo { get; set; }
        public string Name { get; set; }
        public string FatherName { get; set; }
        public string MobileNo { get; set; }
        public string NidNumber { get; set; }
        public string BirthCertificateNo { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string Picture { get; set; }
        public string NIDOrBCImage { get; set; }
        public byte Status { get; set; }
    }
}
