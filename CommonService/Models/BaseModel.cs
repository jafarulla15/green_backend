using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.Models
{
    public class BaseModel : PrimaryKeyModel, IInstituteInfo
    {
        public long InstituteId { get; set; }
        public long CampusId { get; set; }
        public long? FacultyId { get; set; }
        public long? DepartmentId { get; set; }
        public string ActionHistory { get; set; }
        public string UpdatedHistory { get; set; }

        [NotMapped]
        public ActionHistory ObjActionHistory
        {
            get
            {
                if (ActionHistory != null)
                    return JsonConvert.DeserializeObject<ActionHistory>(ActionHistory);
                else
                    return new ActionHistory();
            }
            set { }
        }
    }
}
