using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public partial class FeeSetting : BaseModel
    {
        public string FeeSettingNo { get; set; }
        public string ClassSettingsId { get; set; }
        public long FeeId { get; set; }
        public byte ApplicableTypeId { get; set; }
        public decimal FeeAmount { get; set; }
        public string NotApplicableForWhom { get; set; }
        public DateTime ValidFromDate { get; set; }
        public DateTime? ValidToDate { get; set; }
        public DateTime? ApplicableForDate { get; set; }
        //public long CapturedBy { get; set; }
        //public DateTime CapturedDate { get; set; }
        //public long? UpdatedBy { get; set; }
        //public DateTime? UpdatedDate { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public FeePayable FeePayable { get; set; }
        [NotMapped]
        public FeeSpecificDate FeeSpecificDate { get; set; }
        [NotMapped]
        public List<long> ObjClassSettingsId
        {
            get
            {
                return JsonConvert.DeserializeObject<List<long>>(ClassSettingsId);
            }
            set => ClassSettingsId = JsonConvert.SerializeObject(value);
        }
    }
}
