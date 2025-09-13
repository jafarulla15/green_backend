using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class SyndicateMeeting : BaseModel
    {
        public string SyndicateMeetingNo { get; set; }
        public DateTime? CallDate { get; set; }
        public DateTime MeetingDate { get; set; }
        public TimeSpan MeetingTime { get; set; }
        public string MeetingLocation { get; set; }
        public string NotifiedMember { get; set; }
        public string AgendaWithDecision { get; set; }
        public byte Status { get; set; }

        [NotMapped]
        public List<AgendaWithDecision> ObjAgendaWithDecision
        {
            get
            {
                return JsonConvert.DeserializeObject<List<AgendaWithDecision>>(AgendaWithDecision);
            }
            set => AgendaWithDecision = JsonConvert.SerializeObject(value,
                    new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    });
        }
    }
}
