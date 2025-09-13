using System;
using System.Collections.Generic;

namespace Common.ViewModels
{
    public class HostelNameViewModel: BaseViewModel
    {
        public string HostelNameNo { get; set; }
        public string Name { get; set; }
        public byte HostelType { get; set; }
        public string Location { get; set; }
        public byte NumberOfFloor { get; set; }
        public List<FloorWithRoomViewModel> FloorWithRoom { get; set; }
    }
    public class HostelDetailsViewModel: HostelNameViewModel
    {
        public string HostelTypeString { get; set; }
        public string StatusName { get; set; }
        public bool? IsDeletable { get; set; }
    }
    public class FloorWithRoomViewModel
    {
        public int FloorId { get; set; }
        public string FloorName { get; set; }
        public decimal? FloorSize { get; set; }
        public int NumberOfRoom { get; set; }
        public List<RoomWithSeatViewModel> RoomWithSeat { get; set; }
    }
    public class RoomWithSeatViewModel
    {
        public int RoomId { get; set; }
        public string RoomNo { get; set; }
        public int NumberOfSeat { get; set; }
        public List<SeatViewModel> Seats { get; set; }
    }
    public class SeatViewModel
    {
        public int SeatId { get; set; }
        public long BoarderId { get; set; }
        public string SeatNo { get; set; }
        public string SeatName { get; set; }
    }
    public class HostelAddDataModel
    {
        public long HostelId { get; set; }
        public string HostelName { get; set; }
        public List<SeatViewModel> AvailableSeat { get; set; }
        public List<BoarderInfoModel> HostelBoarder { get; set; }
    }
    public class BoarderInfoModel
    {
        public long BoarderId { get; set; }
        public string BoarderName { get; set; }
        public long SeatId { get; set; }
    }
}
