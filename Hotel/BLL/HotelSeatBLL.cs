using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Hotel.Common;
using Newtonsoft.Json;

namespace Hotel.BLL
{
    public class HotelSeatBLL
    {
        private readonly IRepository<HotelSeat> hotelSeatRepository;
        private readonly IRepository<HotelName> hotelNameRepository;
        private readonly IRepository<HotelFloor> hotelFloorRepository;
        private readonly IRepository<HotelRoom> hotelRoomRepository;
        public HotelSeatBLL(IRepository<HotelSeat> hotelSeatRepository, IRepository<HotelName> hotelNameRepository,
            IRepository<HotelFloor> hotelFloorRepository, IRepository<HotelRoom> hotelRoomRepository)
        {
            this.hotelSeatRepository = hotelSeatRepository;
            this.hotelNameRepository = hotelNameRepository;
            this.hotelFloorRepository = hotelFloorRepository;
            this.hotelRoomRepository = hotelRoomRepository;
        }
        public async Task<ResponseMessage> CreateHotelSeat(HotelSeatViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HotelSeat>
                    (await hotelSeatRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HotelSeat hotelSeat = new HotelSeat()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HotelSeatNo = codeAndId.No,
                    HotelId = model.HotelId,
                    HotelSeatName = model.HotelSeatName,
                    BedTypeId = model.BedTypeId,
                    RoomId = model.RoomId,
                    FloorId = model.FloorId,
                    Status = (byte)Status.Active,
                };
                (hotelSeat, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HotelSeat>("Create", hotelSeat, token);
                HotelSeat result = await hotelSeatRepository.AddAsync(hotelSeat);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hotel Seat Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hotel Seat! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHotelSeat(HotelSeatViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HotelSeat hotelSeat = await hotelSeatRepository.GetAsync((long)model.Id);
                HotelSeat oldHotel = HistoryDetector.CloneObject<HotelSeat>(hotelSeat);
                if (hotelSeat != null)
                {
                    bool isChanges = false;
                    hotelSeat.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    hotelSeat.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;

                    hotelSeat.HotelId = model.HotelId;
                    hotelSeat.HotelSeatName = model.HotelSeatName;
                    hotelSeat.BedTypeId = model.BedTypeId;
                    hotelSeat.RoomId = model.RoomId;
                    hotelSeat.FloorId = model.FloorId;

                    hotelSeat = HistoryDetector.ObjectChangeDetector<HotelSeat>(oldHotel, hotelSeat, token, out isChanges);
                    if (isChanges)
                    {
                        HotelSeat result = await hotelSeatRepository.UpdateAsync(hotelSeat);
                        response.ResponseObj = result;
                        response.Message = "Hotel Seat Updated Successfully";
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
                response.Message = "Failed To Update Hotel Seat Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHotelSeat(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelSeat hotelSeat = await hotelSeatRepository.GetAsync(id);
                    if (hotelSeat != null && DataController.IsReturnable(hotelSeat, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HotelSeat>(hotelSeat, "HotelSeatId"))
                        {

                            await hotelSeatRepository.DeleteAsync(hotelSeat);
                            response.Message = "Hotel Seat Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hotelSeat;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Seat";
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
        public async Task<ResponseMessage> SearchHotelSeat(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelSeat hotelSeat = await hotelSeatRepository.GetAsync(id);
                    if (hotelSeat != null && DataController.IsReturnable(hotelSeat, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelSeat;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HotelSeat> hotelSeats = await DataController.GetDataList<HotelSeat>(token);
                    if (hotelSeats.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelSeats;
                    }
                    else
                    {
                        response.Message = "Not found any HotelSeat";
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

        public async Task<ResponseMessage> SearchHotelSeatForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<HotelSeatDetailsViewModel> hotelSeatNameDetailsViewModels = new List<HotelSeatDetailsViewModel>();
                (List<HotelSeat> hotelSeats, long count) = await TableDataProvider.GetTableData2<HotelSeat>(request.Content, token);
                if (hotelSeats.Count > 0)
                {
                    foreach (HotelSeat hotelSeat in hotelSeats)
                    {
                        HotelSeatDetailsViewModel hotelSeatNameDetailsViewModel = new HotelSeatDetailsViewModel
                        {
                            Id = hotelSeat.Id,
                            InstituteId = hotelSeat.InstituteId,
                            CampusId = hotelSeat.CampusId,
                            HotelSeatNo = hotelSeat.HotelSeatNo,
                            HotelId = hotelSeat.HotelId,
                            HotelSeatName = hotelSeat.HotelSeatName,
                            BedTypeId = hotelSeat.BedTypeId,
                            RoomId = hotelSeat.RoomId,
                            FloorId = hotelSeat.FloorId,
                            HotelName = hotelNameRepository.Get(hotelSeat.HotelId).Name,
                            FloorName = hotelFloorRepository.Get(hotelSeat.FloorId).HotelFloorName,
                            RoomName = hotelRoomRepository.Get(hotelSeat.RoomId).HotelRoomName,
                            BedTypeName = Formater.GetEnumValueDescription<BedType>(hotelSeat.BedTypeId),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelSeat.Status),
                            Status = hotelSeat.Status
                        };
                        hotelSeatNameDetailsViewModels.Add(hotelSeatNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hotelSeatNameDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HotelSeat>(request.Content, "Status", token),
                    hotelBedTypeOptions = TableDataProvider.GetAllStatusWithValue<BedType, HotelSeat>(request.Content, "BedTypeId", token),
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
                    HotelSeat hotelSeat = await hotelSeatRepository.GetAsync(id);
                    if (hotelSeat != null)
                    {
                        HotelSeatDetailsViewModel hotelSeatNameDetailsViewModel = new HotelSeatDetailsViewModel
                        {
                            Id = hotelSeat.Id,
                            HotelSeatNo = hotelSeat.HotelSeatNo,
                            HotelSeatName = hotelSeat.HotelSeatName,
                            HotelName = hotelNameRepository.Get(hotelSeat.HotelId).Name,
                            FloorName = hotelFloorRepository.Get(hotelSeat.FloorId).HotelFloorName,
                            RoomName = hotelRoomRepository.Get(hotelSeat.RoomId).HotelRoomName,
                            BedTypeName = Formater.GetEnumValueDescription<BedType>(hotelSeat.BedTypeId),
                            ActionHistory = await HistoryDetector.GetHistory(hotelSeat.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelSeat.Status)
                        };
                        response.ResponseObj = hotelSeatNameDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hotel Seat";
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
