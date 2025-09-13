using Common.ViewModels;
using Common.Models;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations.Schema;

namespace Common.EntityModels
{
    public class HostelName : BaseModel
    {
        public string HostelNameNo { get; set; }
        public string Name { get; set; }
        public byte HostelType { get; set; }
        public string Location { get; set; }
        public byte NumberOfFloor { get; set; }
        public string FloorWithRoom { get; set; }
        public byte Status { get; set; }
        [NotMapped]
        public List<FloorWithRoomViewModel> ObjFloorWithRoom
        {
            get
            {
                return JsonConvert.DeserializeObject<List<FloorWithRoomViewModel>>(FloorWithRoom);
            }
            set => FloorWithRoom = JsonConvert.SerializeObject(value);
        }
    }
}
