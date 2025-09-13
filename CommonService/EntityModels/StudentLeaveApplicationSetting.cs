using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class StudentLeaveApplicationSetting : BaseModel
    {
        public string StudentLeaveApplicationSettingNo { get; set; }
        public string ClassSettingId { get; set; }
        public long EmployeeId { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public List<long> ObjClassSettingsId
        {
            get
            {
                return JsonConvert.DeserializeObject<List<long>>(ClassSettingId);
            }
            set => ClassSettingId = JsonConvert.SerializeObject(value);
        }
    }
}
