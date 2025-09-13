using Common.Models;

namespace Common.EntityModels
{
    public partial class AcademicInstitute : BaseModel
    {
        public string AcademicInstituteNo { get; set; }
        public string AcademicInstituteName { get; set; }
        public string Address { get; set; }
        public byte Status { get; set; }
    }
}
