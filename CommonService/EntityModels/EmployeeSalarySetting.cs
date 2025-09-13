using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class EmployeeSalarySetting : BaseModel
    {
        public string EmployeeSalarySettingNo { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string EmployeesId { get; set; }
        public byte SettingType { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public EmployeeSalaryPayable EmployeeSalaryPayable { get; set; }
        [NotMapped]
        public List<long> ObjEmployeesId
        {
            get
            {
                return JsonConvert.DeserializeObject<List<long>>(EmployeesId);
            }
            set => EmployeesId = JsonConvert.SerializeObject(value);
        }
    }
}
