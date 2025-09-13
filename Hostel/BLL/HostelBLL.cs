using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Hostel.Common;
using Newtonsoft.Json;

namespace Hostel.BLL
{
    public class HostelBLL
    {
        private readonly IRepository<HostelName> hostelRepository;
        public HostelBLL(IRepository<HostelName> hostelRepository)
        {
            this.hostelRepository = hostelRepository;
        }
        public async Task<ResponseMessage> CreateHostel(HostelNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HostelName>
                    (await hostelRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                string floorWithRoomDetails = GetFloorWithRoomDetails(model.FloorWithRoom);
                HostelName hostel = new HostelName()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HostelNameNo = codeAndId.No,
                    Name = model.Name,
                    HostelType = model.HostelType,
                    NumberOfFloor = model.NumberOfFloor,
                    FloorWithRoom = floorWithRoomDetails,
                    Location = model.Location,
                    Status = (byte)Status.Active,
                };
                (hostel, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HostelName>("Create", hostel, token);
                HostelName result = await hostelRepository.AddAsync(hostel);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hostel Name Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hostel Name! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHostel(HostelNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HostelName hostel = await hostelRepository.GetAsync((long)model.Id);
                HostelName oldHostel = HistoryDetector.CloneObject<HostelName>(hostel);
                if (hostel != null)
                {
                    bool isChanges = false;
                    hostel.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    hostel.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    hostel.Name = model.Name;
                    hostel.HostelType = model.HostelType;
                    hostel.NumberOfFloor = model.NumberOfFloor;
                    hostel.FloorWithRoom = JsonConvert.SerializeObject(model.FloorWithRoom);
                    hostel.Location = model.Location;

                    HistoryDetector.ObjectChangeDetector<HostelName>(oldHostel, hostel, token, out isChanges);
                    if (isChanges)
                    {
                        HostelName result = await hostelRepository.UpdateAsync(hostel);
                        response.ResponseObj = result;
                        response.Message = "Hostel Name Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Hostel Name Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHostel(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HostelName hostel = await hostelRepository.GetAsync(id);
                    if (hostel != null && DataController.IsReturnable(hostel, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HostelName>(hostel, "HostelId"))
                        {

                            await hostelRepository.DeleteAsync(hostel);
                            response.Message = "Hostel Name Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hostel;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hostel Name";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchHostel(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HostelName hostel = await hostelRepository.GetAsync(id);
                    if (hostel != null && DataController.IsReturnable(hostel, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hostel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HostelName> hostels = await DataController.GetDataList<HostelName>(token);
                    if (hostels.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hostels;
                    }
                    else
                    {
                        response.Message = "Not found any HostelName";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

        public async Task<ResponseMessage> SearchHostelForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<HostelDetailsViewModel> hostelViewModels = new List<HostelDetailsViewModel>();
                (List<HostelName> hostels, long count) = await TableDataProvider.GetTableData2<HostelName>(request.Content, token);
                if (hostels.Count > 0)
                {
                    foreach (HostelName hostel in hostels)
                    {
                        HostelDetailsViewModel hostelViewModel = new HostelDetailsViewModel
                        {
                            Id = hostel.Id,
                            InstituteId = hostel.InstituteId,
                            CampusId = hostel.CampusId,
                            HostelNameNo = hostel.HostelNameNo,
                            Name = hostel.Name,
                            Location = hostel.Location,
                            HostelTypeString = Formater.GetEnumValueDescription<HostelType>(hostel.HostelType),
                            StatusName = Formater.GetEnumValueDescription<Status>(hostel.Status),
                            Status = hostel.Status,
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(hostel)
                        };
                        hostelViewModels.Add(hostelViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hostelViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HostelName>(request.Content, "Status", token),
                    hostelTypeOptions = TableDataProvider.GetAllStatusWithValue<HostelType, HostelName>(request.Content, "HostelType", token),
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    HostelName hostel = await hostelRepository.GetAsync(id);
                    if (hostel != null)
                    {
                        HostelDetailsViewModel hostelViewModel = new HostelDetailsViewModel
                        {
                            Id = hostel.Id,
                            HostelNameNo = hostel.HostelNameNo,
                            Name = hostel.Name,
                            Location = hostel.Location,
                            HostelTypeString = hostel.HostelType == 1 ? "Man" : "Woman",
                            NumberOfFloor = hostel.NumberOfFloor,
                            ActionHistory = await HistoryDetector.GetHistory(hostel.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(hostel.Status)
                        };
                        response.ResponseObj = hostelViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hostel Name";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<HostelName> hostels = await DataController.GetDataList<HostelName>(token);
                response.ResponseObj = hostels;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public string GetFloorWithRoomDetails(List<FloorWithRoomViewModel> models)
        {
            List<FloorWithRoomViewModel> floorWithRoomViewModels = new List<FloorWithRoomViewModel>();
            try
            {
                int floorId = 0;
                int roomId = 0;
                int seatId = 0;
                foreach (FloorWithRoomViewModel model in models)
                {
                    FloorWithRoomViewModel floorWithRoomViewModel = new FloorWithRoomViewModel
                    {
                        FloorId = floorId + 1,
                        FloorName = model.FloorName,
                        NumberOfRoom = model.NumberOfRoom,
                        FloorSize = model.FloorSize
                    };
                    List<RoomWithSeatViewModel> roomWithSeatViewModels = new List<RoomWithSeatViewModel>();
                    foreach (RoomWithSeatViewModel room in model.RoomWithSeat)
                    {
                        RoomWithSeatViewModel roomWithSeatViewModel = new RoomWithSeatViewModel
                        {
                            RoomId = roomId + 1,
                            RoomNo = room.RoomNo,
                            NumberOfSeat = room.NumberOfSeat
                        };
                        roomWithSeatViewModels.Add(roomWithSeatViewModel);
                        List<SeatViewModel> seatViewModels = new List<SeatViewModel>();

                        foreach (SeatViewModel seat in room.Seats)
                        {
                            SeatViewModel seatViewModel = new SeatViewModel
                            {
                                SeatId = seatId + 1,
                                BoarderId = 0,
                                SeatNo = seat.SeatNo,
                                SeatName = seat.SeatName
                            };
                            seatId++;
                            seatViewModels.Add(seatViewModel);
                        }
                        roomWithSeatViewModel.Seats = seatViewModels;
                        roomId++;
                    }
                    floorWithRoomViewModel.RoomWithSeat = roomWithSeatViewModels;
                    floorWithRoomViewModels.Add(floorWithRoomViewModel);
                    floorId++;
                };
            }
            catch (Exception e)
            {

            }
            return JsonConvert.SerializeObject(floorWithRoomViewModels);
        }
    }
}
