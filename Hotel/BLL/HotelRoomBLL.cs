using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Hotel.Common;
using Newtonsoft.Json;

namespace Hotel.BLL
{
    public class HotelRoomBLL
    {
        private readonly IRepository<HotelRoom> hotelRoomRepository;
        private readonly IRepository<HotelName> hotelNameRepository;
        private readonly IRepository<HotelFloor> hotelFloorRepository;
        public HotelRoomBLL(IRepository<HotelRoom> hotelRoomRepository, IRepository<HotelName> hotelNameRepository,
            IRepository<HotelFloor> hotelFloorRepository)
        {
            this.hotelRoomRepository = hotelRoomRepository;
            this.hotelNameRepository = hotelNameRepository;
            this.hotelFloorRepository = hotelFloorRepository;
        }
        public async Task<ResponseMessage> CreateHotelRoom(HotelRoomViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HotelRoom>
                    (await hotelRoomRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HotelRoom hotelRoom = new HotelRoom()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HotelRoomNo = codeAndId.No,
                    HotelRoomName = model.HotelRoomName,
                    FloorId = model.FloorId,
                    HotelId = model.HotelId,
                    RoomTypeId = model.RoomTypeId,
                    RoomSize = model.RoomSize,
                    HelpNumber = model.HelpNumber,
                    NumberOfWindow = model.NumberOfWindow,
                    TotalSeat = model.TotalSeat,
                    TotalWashRoom = model.TotalWashRoom,
                    Status = (byte)Status.Active,
                };
                (hotelRoom, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HotelRoom>("Create", hotelRoom, token);
                HotelRoom result = await hotelRoomRepository.AddAsync(hotelRoom);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hotel Room Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hotel Room! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHotelRoom(HotelRoomViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HotelRoom hotelRoom = await hotelRoomRepository.GetAsync((long)model.Id);
                HotelRoom oldHotelRoom = HistoryDetector.CloneObject<HotelRoom>(hotelRoom);
                if (hotelRoom != null)
                {
                    bool isChanges = false;
                    hotelRoom.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    hotelRoom.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;

                    hotelRoom.HotelRoomName = model.HotelRoomName;
                    hotelRoom.FloorId = model.FloorId;
                    hotelRoom.HotelId = model.HotelId;
                    hotelRoom.RoomTypeId = model.RoomTypeId;
                    hotelRoom.RoomSize = model.RoomSize;
                    hotelRoom.HelpNumber = model.HelpNumber;
                    hotelRoom.NumberOfWindow = model.NumberOfWindow;
                    hotelRoom.TotalSeat = model.TotalSeat;
                    hotelRoom.TotalWashRoom = model.TotalWashRoom;

                    hotelRoom = HistoryDetector.ObjectChangeDetector<HotelRoom>(oldHotelRoom, hotelRoom, token, out isChanges);
                    if (isChanges)
                    {
                        HotelRoom result = await hotelRoomRepository.UpdateAsync(hotelRoom);
                        response.ResponseObj = result;
                        response.Message = "Hotel Room Updated Successfully";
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
                response.Message = "Failed To Update Hotel Room Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHotelRoom(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelRoom hotelRoom = await hotelRoomRepository.GetAsync(id);
                    if (hotelRoom != null && DataController.IsReturnable(hotelRoom, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HotelRoom>(hotelRoom, "HotelRoomId"))
                        {

                            await hotelRoomRepository.DeleteAsync(hotelRoom);
                            response.Message = "Hotel Room Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hotelRoom;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Room";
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
        public async Task<ResponseMessage> SearchHotelRoom(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelRoom hotelRoom = await hotelRoomRepository.GetAsync(id);
                    if (hotelRoom != null && DataController.IsReturnable(hotelRoom, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelRoom;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HotelRoom> hotelRooms = await DataController.GetDataList<HotelRoom>(token);
                    if (hotelRooms.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelRooms;
                    }
                    else
                    {
                        response.Message = "Not found any HotelRoom";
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

        public async Task<ResponseMessage> SearchHotelRoomForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<HotelRoomDetailsViewModel> hotelRoomDetailsViewModels = new List<HotelRoomDetailsViewModel>();
                (List<HotelRoom> hotelRooms, long count) = await TableDataProvider.GetTableData2<HotelRoom>(request.Content, token);
                if (hotelRooms.Count > 0)
                {
                    foreach (HotelRoom hotelRoom in hotelRooms)
                    {
                        HotelRoomDetailsViewModel hotelRoomDetailsViewModel = new HotelRoomDetailsViewModel
                        {
                            Id = hotelRoom.Id,
                            InstituteId = hotelRoom.InstituteId,
                            CampusId = hotelRoom.CampusId,
                            HotelRoomNo = hotelRoom.HotelRoomNo,
                            HotelRoomName = hotelRoom.HotelRoomName,
                            HelpNumber = hotelRoom.HelpNumber,
                            HotelName = hotelNameRepository.Get(hotelRoom.HotelId).Name,
                            FloorName = hotelFloorRepository.Get(hotelRoom.FloorId).HotelFloorName,
                            FloorId = hotelRoom.FloorId,
                            HotelId = hotelRoom.HotelId,
                            RoomSize = hotelRoom.RoomSize,
                            NumberOfWindow = hotelRoom.NumberOfWindow,
                            TotalSeat = hotelRoom.TotalSeat,
                            TotalWashRoom = hotelRoom.TotalWashRoom,
                            RoomTypeId = hotelRoom.RoomTypeId,
                            RoomTypeName = Formater.GetEnumValueDescription<RoomType>(hotelRoom.RoomTypeId),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelRoom.Status),
                            Status = hotelRoom.Status
                        };
                        hotelRoomDetailsViewModels.Add(hotelRoomDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hotelRoomDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HotelRoom>(request.Content, "Status", token),
                    hotelRoomTypeOptions = TableDataProvider.GetAllStatusWithValue<RoomType, HotelRoom>(request.Content, "RoomTypeId", token),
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
                    HotelRoom hotelRoom = await hotelRoomRepository.GetAsync(id);
                    if (hotelRoom != null)
                    {
                        HotelRoomDetailsViewModel hotelRoomDetailsViewModel = new HotelRoomDetailsViewModel
                        {
                            Id = hotelRoom.Id,
                            InstituteId = hotelRoom.InstituteId,
                            CampusId = hotelRoom.CampusId,
                            HotelRoomNo = hotelRoom.HotelRoomNo,
                            HotelRoomName = hotelRoom.HotelRoomName,
                            HelpNumber = hotelRoom.HelpNumber,
                            HotelName = hotelNameRepository.Get(hotelRoom.HotelId).Name,
                            FloorName = hotelFloorRepository.Get(hotelRoom.FloorId).HotelFloorName,
                            FloorId = hotelRoom.FloorId,
                            HotelId = hotelRoom.HotelId,
                            RoomSize = hotelRoom.RoomSize,
                            NumberOfWindow = hotelRoom.NumberOfWindow,
                            TotalSeat = hotelRoom.TotalSeat,
                            TotalWashRoom = hotelRoom.TotalWashRoom,
                            RoomTypeId = hotelRoom.RoomTypeId,
                            RoomTypeName = Formater.GetEnumValueDescription<RoomType>(hotelRoom.RoomTypeId),
                            ActionHistory = await HistoryDetector.GetHistory(hotelRoom.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelRoom.Status),
                            Status = hotelRoom.Status
                        };
                        response.ResponseObj = hotelRoomDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hotel Room";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
