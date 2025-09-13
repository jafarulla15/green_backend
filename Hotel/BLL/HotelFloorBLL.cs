using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Hotel.Common;
using Newtonsoft.Json;

namespace Hotel.BLL
{
    public class HotelFloorBLL
    {
        private readonly IRepository<HotelFloor> hotelFloorRepository;
        private readonly IRepository<HotelName> hotelNameRepository;
        public HotelFloorBLL(IRepository<HotelFloor> hotelFloorRepository, IRepository<HotelName> hotelNameRepository)
        {
            this.hotelFloorRepository = hotelFloorRepository;
            this.hotelNameRepository = hotelNameRepository;
        }
        public async Task<ResponseMessage> CreateHotelFloor(HotelFloorViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HotelFloor>
                    (await hotelFloorRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HotelFloor hotelFloor = new HotelFloor()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HotelFloorNo = codeAndId.No,
                    HotelFloorName = model.HotelFloorName,
                    FloorSize = model.FloorSize,
                    HotelId = model.HotelId,
                    TotalRoom = model.TotalRoom,
                    TotalSeat = model.TotalSeat,
                    TotalWashRoom = model.TotalWashRoom,
                    Status = (byte)Status.Active,
                };
                (hotelFloor, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HotelFloor>("Create", hotelFloor, token);
                HotelFloor result = await hotelFloorRepository.AddAsync(hotelFloor);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hotel Floor Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hotel Floor! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHotelFloor(HotelFloorViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HotelFloor hotelFloor = await hotelFloorRepository.GetAsync((long)model.Id);
                HotelFloor oldHotel = HistoryDetector.CloneObject<HotelFloor>(hotelFloor);
                if (hotelFloor != null)
                {
                    bool isChanges = false;
                    hotelFloor.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    hotelFloor.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;

                    hotelFloor.HotelFloorName = model.HotelFloorName;
                    hotelFloor.FloorSize = model.FloorSize;
                    hotelFloor.HotelId = model.HotelId;
                    hotelFloor.TotalRoom = model.TotalRoom;
                    hotelFloor.TotalSeat = model.TotalSeat;
                    hotelFloor.TotalWashRoom = model.TotalWashRoom;

                    hotelFloor = HistoryDetector.ObjectChangeDetector<HotelFloor>(oldHotel, hotelFloor, token, out isChanges);
                    if (isChanges)
                    {
                        HotelFloor result = await hotelFloorRepository.UpdateAsync(hotelFloor);
                        response.ResponseObj = result;
                        response.Message = "Hotel Floor Updated Successfully";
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
                response.Message = "Failed To Update Hotel Floor Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHotelFloor(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelFloor hotelFloor = await hotelFloorRepository.GetAsync(id);
                    if (hotelFloor != null && DataController.IsReturnable(hotelFloor, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HotelFloor>(hotelFloor, "HotelFloorId"))
                        {

                            await hotelFloorRepository.DeleteAsync(hotelFloor);
                            response.Message = "Hotel Floor Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hotelFloor;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Floor";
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
        public async Task<ResponseMessage> SearchHotelFloor(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelFloor hotelFloor = await hotelFloorRepository.GetAsync(id);
                    if (hotelFloor != null && DataController.IsReturnable(hotelFloor, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelFloor;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HotelFloor> hotelFloors = await DataController.GetDataList<HotelFloor>(token);
                    if (hotelFloors.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelFloors;
                    }
                    else
                    {
                        response.Message = "Not found any HotelFloor";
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

        public async Task<ResponseMessage> SearchHotelFloorForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<HotelFloorDetailsViewModel> hotelFloorNameDetailsViewModels = new List<HotelFloorDetailsViewModel>();
                (List<HotelFloor> hotelFloors, long count) = await TableDataProvider.GetTableData2<HotelFloor>(request.Content, token);
                if (hotelFloors.Count > 0)
                {
                    foreach (HotelFloor hotelFloor in hotelFloors)
                    {
                        HotelFloorDetailsViewModel hotelFloorNameDetailsViewModel = new HotelFloorDetailsViewModel
                        {
                            Id = hotelFloor.Id,
                            InstituteId = hotelFloor.InstituteId,
                            CampusId = hotelFloor.CampusId,
                            HotelFloorNo = hotelFloor.HotelFloorNo,
                            HotelFloorName = hotelFloor.HotelFloorName,
                            TotalRoom = hotelFloor.TotalRoom,
                            TotalSeat = hotelFloor.TotalSeat,
                            FloorSize = hotelFloor.FloorSize,
                            HotelName = hotelNameRepository.Get(hotelFloor.HotelId).Name,
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelFloor.Status),
                            Status = hotelFloor.Status
                        };
                        hotelFloorNameDetailsViewModels.Add(hotelFloorNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hotelFloorNameDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HotelFloor>(request.Content, "Status", token)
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
                    HotelFloor hotelFloor = await hotelFloorRepository.GetAsync(id);
                    if (hotelFloor != null)
                    {
                        HotelFloorDetailsViewModel hotelFloorNameDetailsViewModel = new HotelFloorDetailsViewModel
                        {
                            Id = hotelFloor.Id,
                            HotelFloorNo = hotelFloor.HotelFloorNo,
                            HotelFloorName = hotelFloor.HotelFloorName,
                            TotalRoom = hotelFloor.TotalRoom,
                            TotalSeat = hotelFloor.TotalSeat,
                            HotelName = hotelNameRepository.Get(hotelFloor.HotelId).Name,
                            TotalWashRoom = hotelFloor.TotalWashRoom,
                            FloorSize = hotelFloor.FloorSize,
                            HotelId = hotelFloor.HotelId,
                            ActionHistory = await HistoryDetector.GetHistory(hotelFloor.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelFloor.Status),
                            Status = hotelFloor.Status
                        };
                        response.ResponseObj = hotelFloorNameDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hotel Floor";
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
