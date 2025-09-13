using GreenLeafServiceHelper.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace GreenLeafServiceHelper.EntityModels
{
    public partial class EducationBoard : BaseModel
    {
        public string EducationBoardNo { get; set; }
        public string PrevBoardUniversityName { get; set; }
        public byte BoardOrUniversityType { get; set; }
        public string ClassSettingsId { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public List<long?> ObjClassSettingsId
        {
            get
            {
                if (ClassSettingsId != null)
                {
                    return JsonConvert.DeserializeObject<List<long?>>(ClassSettingsId);
                }
                else
                    return new List<long?>();
            }
            set => ClassSettingsId = JsonConvert.SerializeObject(value);
        }
    }
}
