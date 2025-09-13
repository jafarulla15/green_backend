using Common.EntityModels;

namespace HumanResource.DAL.ViewModel
{
    public class EmpAddDataViewModel
    {
        public List<Designation> Designations { get; set; }
        public List<Institute> Institutes { get; set; }
        public List<Campus> Campuses { get; set; }
    }
}
