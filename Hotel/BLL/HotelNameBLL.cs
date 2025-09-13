using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Hotel.Common;
using Newtonsoft.Json;

namespace Hotel.BLL
{
    public class HotelNameBLL
    {
        private readonly IRepository<HotelName> hotelRepository;
        public HotelNameBLL(IRepository<HotelName> hotelRepository)
        {
            this.hotelRepository = hotelRepository;
        }
        public async Task<ResponseMessage> CreateHotel(HotelNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HotelName>
                    (await hotelRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HotelName hotelName = new HotelName()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HotelNameNo = codeAndId.No,
                    Name = model.Name,
                    HotelTypeId = model.HotelTypeId,
                    Location = model.Location,
                    Mobile = model.Mobile,
                    Phone  =   model.Phone,
                    Email = model.Email,
                    TotalSeat = model.TotalSeat,
                    TotalFloor = model.TotalFloor,
                    TotalRoom = model.TotalRoom,
                    WebAddress = model.WebAddress,
                    HotLineNumber = model.HotLineNumber,
                    TotalWashRoom  = model.TotalWashRoom,                    
                    Status = (byte)Status.Active,
                };
                (hotelName, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HotelName>("Create", hotelName, token);
                HotelName result = await hotelRepository.AddAsync(hotelName);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hotel Name Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hotel Name! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHotel(HotelNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HotelName hotelName = await hotelRepository.GetAsync((long)model.Id);
                HotelName oldHotel = HistoryDetector.CloneObject<HotelName>(hotelName);
                if (hotelName != null)
                {
                    bool isChanges = false;
                    hotelName.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    hotelName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    hotelName.Name = model.Name;
                    hotelName.HotelTypeId = model.HotelTypeId;
                    hotelName.Location = model.Location;
                    hotelName.Mobile = model.Mobile;
                    hotelName.Phone = model.Phone;
                    hotelName.Email = model.Email;
                    hotelName.TotalSeat = model.TotalSeat;
                    hotelName.TotalFloor = model.TotalFloor;
                    hotelName.TotalRoom = model.TotalRoom;
                    hotelName.WebAddress = model.WebAddress;
                    hotelName.HotLineNumber = model.HotLineNumber;
                    hotelName.TotalWashRoom = model.TotalWashRoom;

                    hotelName = HistoryDetector.ObjectChangeDetector<HotelName>(oldHotel, hotelName, token, out isChanges);
                    if (isChanges)
                    {
                        HotelName result = await hotelRepository.UpdateAsync(hotelName);
                        response.ResponseObj = result;
                        response.Message = "Hotel Name Updated Successfully";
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
                response.Message = "Failed To Update Hotel Name Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHotel(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelName hotelName = await hotelRepository.GetAsync(id);
                    if (hotelName != null && DataController.IsReturnable(hotelName, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HotelName>(hotelName, "HotelId"))
                        {
                            await hotelRepository.DeleteAsync(hotelName);
                            response.Message = "Hotel Name Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hotelName;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Name";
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
        public async Task<ResponseMessage> SearchHotel(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelName hotelName = await hotelRepository.GetAsync(id);
                    if (hotelName != null && DataController.IsReturnable(hotelName, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelName;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HotelName> hotelNames = await DataController.GetDataList<HotelName>(token);
                    if (hotelNames.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelNames;
                    }
                    else
                    {
                        response.Message = "Not found any HotelName";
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

        public async Task<ResponseMessage> SearchHotelForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<HotelNameDetailsViewModel> hotelNameDetailsViewModels = new List<HotelNameDetailsViewModel>();
                (List<HotelName> hotelNames, long count) = await TableDataProvider.GetTableData2<HotelName>(request.Content, token);
                if (hotelNames.Count > 0)
                {
                    foreach (HotelName hotelName in hotelNames)
                    {
                        HotelNameDetailsViewModel hotelNameDetailsViewModel = new HotelNameDetailsViewModel
                        {
                            Id = hotelName.Id,
                            InstituteId = hotelName.InstituteId,
                            CampusId = hotelName.CampusId,
                            HotelNameNo = hotelName.HotelNameNo,
                            Name = hotelName.Name,
                            Location = hotelName.Location,
                            HotLineNumber = hotelName.HotLineNumber,
                            Email = hotelName.Email,
                            HotelTypeName = Formater.GetEnumValueDescription<HotelType>(hotelName.HotelTypeId),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelName.Status),
                            Status = hotelName.Status
                        };
                        hotelNameDetailsViewModels.Add(hotelNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hotelNameDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HotelName>(request.Content, "Status", token),
                    hotelTypeOptions = TableDataProvider.GetAllStatusWithValue<HotelType, HotelName>(request.Content, "HotelTypeId", token),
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
                    HotelName hotelName = await hotelRepository.GetAsync(id);
                    if (hotelName != null)
                    {
                        HotelNameDetailsViewModel hotelNameDetailsViewModel = new HotelNameDetailsViewModel
                        {
                            Id = hotelName.Id,
                            InstituteId = hotelName.InstituteId,
                            CampusId = hotelName.CampusId,
                            HotelNameNo = hotelName.HotelNameNo,
                            Name = hotelName.Name,
                            HotelTypeId = hotelName.HotelTypeId,
                            Location = hotelName.Location,
                            Mobile = hotelName.Mobile,
                            Phone = hotelName.Phone,
                            Email = hotelName.Email,                            
                            TotalSeat = hotelName.TotalSeat,
                            TotalFloor = hotelName.TotalFloor,
                            TotalRoom = hotelName.TotalRoom,
                            WebAddress = hotelName.WebAddress,
                            HotLineNumber = hotelName.HotLineNumber,
                            TotalWashRoom = hotelName.TotalWashRoom,
                            HotelTypeName = Formater.GetEnumValueDescription<HotelType>(hotelName.HotelTypeId),
                            ActionHistory = await HistoryDetector.GetHistory(hotelName.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelName.Status)
                        };
                        response.ResponseObj = hotelNameDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hotel Name";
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
