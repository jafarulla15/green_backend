using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Hotel.Common;
using Newtonsoft.Json;

namespace Hotel.BLL
{
    public class HotelReservationBLL
    {
        private readonly IRepository<HotelReservation> hotelReservationRepository;
        public HotelReservationBLL(IRepository<HotelReservation> hotelReservationRepository)
        {
            this.hotelReservationRepository = hotelReservationRepository;
        }
        public async Task<ResponseMessage> CreateHotelReservation(HotelReservationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HotelReservation>
                    (await hotelReservationRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HotelReservation hotelReservation = new HotelReservation()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HotelReservationNo = codeAndId.No,
                    BookingRefNo = model.BookingRefNo,
                    ReservationFromDate = model.ReservationFromDate,
                    ReservationToDate = model.ReservationToDate,
                    ReservationFromTime = model.ReservationFromTime,
                    ReservationToTime = model.ReservationToTime,
                    TravelerQty = model.TravelerQty,
                    AgentId = model.AgentId,
                    BookingModeId = model.BookingModeId,
                    GrandTotal = model.GrandTotal,
                    TotalAmount = model.TotalAmount,
                    DiscountAmount = model.DiscountAmount,
                    VATAmount = model.VATAmount,
                    Instrument = model.Instrument,
                    RoomDetails = JsonConvert.SerializeObject(model.RoomDetails),
                    Status = (byte)ReservationEnum.Drafted,
                };
                (hotelReservation, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HotelReservation>("Create", hotelReservation, token);
                HotelReservation result = await hotelReservationRepository.AddAsync(hotelReservation);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hotel Reservation Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hotel Reservation! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHotelReservation(HotelReservationViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HotelReservation hotelReservation = await hotelReservationRepository.GetAsync((long)model.Id);
                HotelReservation oldHotelReservation = HistoryDetector.CloneObject<HotelReservation>(hotelReservation);
                if (hotelReservation != null)
                {
                    bool isChanges = false;
                    hotelReservation.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    hotelReservation.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;

                    hotelReservation.BookingRefNo = model.BookingRefNo;
                    hotelReservation.ReservationFromDate = model.ReservationFromDate;
                    hotelReservation.ReservationToDate = model.ReservationToDate;
                    hotelReservation.ReservationFromTime = model.ReservationFromTime;
                    hotelReservation.ReservationToTime = model.ReservationToTime;
                    hotelReservation.TravelerQty = model.TravelerQty;
                    hotelReservation.AgentId = model.AgentId;

                    hotelReservation = HistoryDetector.ObjectChangeDetector<HotelReservation>(oldHotelReservation, hotelReservation, token, out isChanges);
                    if (isChanges)
                    {
                        HotelReservation result = await hotelReservationRepository.UpdateAsync(hotelReservation);
                        response.ResponseObj = result;
                        response.Message = "Hotel Reservation Updated Successfully";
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
                response.Message = "Failed To Update Hotel Reservation Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHotelReservation(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelReservation hotelReservation = await hotelReservationRepository.GetAsync(id);
                    if (hotelReservation != null && DataController.IsReturnable(hotelReservation, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HotelReservation>(hotelReservation, "HotelReservationId"))
                        {

                            await hotelReservationRepository.DeleteAsync(hotelReservation);
                            response.Message = "Hotel Reservation Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hotelReservation;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Reservation";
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
        public async Task<ResponseMessage> SearchHotelReservation(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelReservation hotelReservation = await hotelReservationRepository.GetAsync(id);
                    if (hotelReservation != null && DataController.IsReturnable(hotelReservation, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelReservation;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HotelReservation> hotelReservations = await DataController.GetDataList<HotelReservation>(token);
                    if (hotelReservations.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelReservations;
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Reservation";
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

        public async Task<ResponseMessage> SearchHotelReservationForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<HotelReservationDetailsViewModel> hotelReservationDetailsViewModels = new List<HotelReservationDetailsViewModel>();
                (List<HotelReservation> hotelReservations, long count) = await TableDataProvider.GetTableData2<HotelReservation>(request.Content, token);
                if (hotelReservations.Count > 0)
                {
                    foreach (HotelReservation hotelReservation in hotelReservations)
                    {
                        HotelReservationDetailsViewModel hotelReservationDetailsViewModel = new HotelReservationDetailsViewModel
                        {
                            Id = hotelReservation.Id,
                            InstituteId = hotelReservation.InstituteId,
                            CampusId = hotelReservation.CampusId,
                            HotelReservationNo = hotelReservation.HotelReservationNo,
                            BookingRefNo = hotelReservation.BookingRefNo,
                            ReservationFromDate = hotelReservation.ReservationFromDate,
                            ReservationToDate = hotelReservation.ReservationToDate,
                            ReservationFromTime = hotelReservation.ReservationFromTime,
                            ReservationToTime = hotelReservation.ReservationToTime,
                            TravelerQty = hotelReservation.TravelerQty,
                            AgentId = hotelReservation.AgentId,
                            ReservationToDateString = Formater.FormatDateddMMyyyy(hotelReservation.ReservationFromDate),
                            ReservationFromDateString = Formater.FormatDateddMMyyyy(hotelReservation.ReservationToDate),
                            StatusName = Formater.GetEnumValueDescription<ReservationEnum>(hotelReservation.Status),
                            Status = hotelReservation.Status
                        };
                        hotelReservationDetailsViewModels.Add(hotelReservationDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hotelReservationDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<ReservationEnum, HotelReservation>(request.Content, "Status", token),
                    hotelReservationTypeOptions = TableDataProvider.GetAllStatusWithValue<HotelType, HotelReservation>(request.Content, "HotelType", token),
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
                    HotelReservation hotelReservation = await hotelReservationRepository.GetAsync(id);
                    if (hotelReservation != null)
                    {
                        HotelReservationDetailsViewModel hotelReservationDetailsViewModel = new HotelReservationDetailsViewModel
                        {
                            Id = hotelReservation.Id,
                            HotelReservationNo = hotelReservation.HotelReservationNo,
                            BookingRefNo = hotelReservation.BookingRefNo,
                            ReservationFromDate = hotelReservation.ReservationFromDate,
                            ReservationToDate = hotelReservation.ReservationToDate,
                            ReservationFromTime = hotelReservation.ReservationFromTime,
                            ReservationToTime = hotelReservation.ReservationToTime,
                            TravelerQty = hotelReservation.TravelerQty,
                            AgentId = hotelReservation.AgentId,
                            ReservationToDateString = Formater.FormatDateddMMyyyy(hotelReservation.ReservationFromDate),
                            ReservationFromDateString = Formater.FormatDateddMMyyyy(hotelReservation.ReservationToDate),
                            ActionHistory = await HistoryDetector.GetHistory(hotelReservation.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<ReservationEnum>(hotelReservation.Status),
                            Status = hotelReservation.Status
                        };
                        response.ResponseObj = hotelReservationDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hotel Reservation";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> HotelReservationAddData(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                List<BankAccount> bankAccounts = await ApiHelper.ApiPostAsync<List<BankAccount>>("0", "BankAccount/search", accessToken);
                List<MobileBankingAccount> mobileBankingAccounts = await ApiHelper.ApiPostAsync<List<MobileBankingAccount>>("0", "MobileBankingAccount/search", accessToken);
                List<HotelAgent> hotelAgents = await DataController.GetActiveDataListAsync<HotelAgent>(token); ;
                response.ResponseObj = new
                {
                    hotelAgents,
                    bankAccounts,
                    mobileBankingAccounts
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> CheckAvailabilityOfSeat(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                RoomVailabilityModel model = JsonConvert.DeserializeObject<RoomVailabilityModel>(request.Content);
                List<HotelReservation> hotelReservations = await DataController.GetActiveDataListAsync<HotelReservation>(token);
                List<HotelRoom> hotelRooms = await DataController.GetActiveDataListAsync<HotelRoom>(token);
                int roomCount = 0;
                int bookedCount = 0;
                List<RoomDetailsModel> roomDetails = new List<RoomDetailsModel>();
                List<RoomDetailsModel> bookedRooms = model.RoomDetails.FindAll(x => x.Qty != 0);
                foreach (RoomDetailsModel item in bookedRooms)
                {
                    roomCount = hotelRooms.FindAll(x => x.TotalSeat == item.RoomTypeId).Count;
                    List<HotelReservation> lstReservations = hotelReservations.FindAll(x => x.ReservationFromDate <= model.ReservationFromDate && x.ReservationToDate >= model.ReservationToDate
                    && x.ReservationFromTime <= model.ReservationFromTime && x.ReservationToTime <= model.ReservationToTime
                    && x.Status != (byte)ReservationEnum.Drafted && x.Status != (byte)ReservationEnum.CheckOut);

                    foreach (HotelReservation reservation in lstReservations)
                    {
                        List<RoomDetailsModel> details = JsonConvert.DeserializeObject<List<RoomDetailsModel>>(reservation.RoomDetails);
                        if (details.Select(x => x.RoomTypeId).Contains(item.RoomTypeId))
                        {
                            bookedCount += details.Find(x => x.RoomTypeId == item.RoomTypeId).Qty;
                        }
                    }
                    if (roomCount > bookedCount && roomCount >= item.Qty)
                    {
                        item.Name = Formater.GetEnumValueDescription<BedType>(item.RoomTypeId) + " room";
                        item.IsAvailable = true;
                    }
                    else
                    {
                        item.IsAvailable = false;
                        item.Message = "There are " + roomCount + " room available";
                    }
                    roomDetails.Add(item);
                }
                response.ResponseObj = roomDetails;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
