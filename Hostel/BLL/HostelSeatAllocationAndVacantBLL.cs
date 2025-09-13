using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Hostel.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Hostel.BLL
{
    public class HostelSeatAllocationAndVacantBLL
    {
        private readonly IRepository<HostelSeatAllocationAndVacant> seatAllocationAndVacantRepository;
        private readonly IRepository<HostelName> hostelRepository;
        private readonly IRepository<HostelBoarder> hostelBoarderRepository;
        public HostelSeatAllocationAndVacantBLL(IRepository<HostelSeatAllocationAndVacant> seatAllocationAndVacantRepository,
            IRepository<HostelName> hostelRepository, IRepository<HostelBoarder> hostelBoarderRepository)
        {
            this.seatAllocationAndVacantRepository = seatAllocationAndVacantRepository;
            this.hostelRepository = hostelRepository;
            this.hostelBoarderRepository = hostelBoarderRepository;
        }
        public async Task<ResponseMessage> CreateHostelSeatAllocationAndVacant(HostelSeatAllocationAndVacantViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HostelSeatAllocationAndVacant>
                    (await seatAllocationAndVacantRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                if (model.IsAllowcation == true)
                {
                    HostelName hostel = await hostelRepository.GetAsync(model.HostelId);
                    List<FloorWithRoomViewModel> floorWithRoomDetails = JsonConvert.DeserializeObject
                        <List<FloorWithRoomViewModel>>(hostel.FloorWithRoom);

                    foreach (var item in model.AllocationAndVacanDetails)
                    {
                        SeatViewModel updatedSeat = floorWithRoomDetails.SelectMany(x =>
                            x.RoomWithSeat.SelectMany(e => e.Seats)).FirstOrDefault(s => s.SeatId == item.SeatId);
                        updatedSeat.BoarderId = item.BoarderId;
                    }
                    hostel.FloorWithRoom = JsonConvert.SerializeObject(floorWithRoomDetails);
                    await hostelRepository.UpdateAsync(hostel);
                }
                else
                {
                    HostelName hostel = await hostelRepository.GetAsync(model.HostelId);
                    List<FloorWithRoomViewModel> floorWithRoomDetails = JsonConvert.DeserializeObject
                        <List<FloorWithRoomViewModel>>(hostel.FloorWithRoom);

                    foreach (var item in model.AllocationAndVacanDetails)
                    {
                        SeatViewModel updatedSeat = floorWithRoomDetails.SelectMany(x =>
                            x.RoomWithSeat.SelectMany(e => e.Seats)).FirstOrDefault(s => s.SeatId == item.SeatId);
                        updatedSeat.BoarderId = 0;
                    }
                    hostel.FloorWithRoom = JsonConvert.SerializeObject(floorWithRoomDetails);
                    await hostelRepository.UpdateAsync(hostel);
                }
                HostelSeatAllocationAndVacant hostelSeatAllocationAndVacant = new HostelSeatAllocationAndVacant()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HostelSeatAllocationAndVacantNo = codeAndId.No,
                    HostelId = model.HostelId,
                    AllocationAndVacantDate = model.AllocationAndVacantDate,
                    AllocationAndVacanDetails = JsonConvert.SerializeObject(model.AllocationAndVacanDetails),
                    IsAllowcation = model.IsAllowcation,
                    Note = model.Note,
                    Status = (byte)Status.Active,
                };
                (hostelSeatAllocationAndVacant, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HostelSeatAllocationAndVacant>("Create", hostelSeatAllocationAndVacant, token);
                HostelSeatAllocationAndVacant result = await seatAllocationAndVacantRepository.AddAsync(hostelSeatAllocationAndVacant);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hostel Seat Allocation And Vacant Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hostel Seat Allocation And Vacant! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHostelSeatAllocationAndVacant(HostelSeatAllocationAndVacantViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HostelSeatAllocationAndVacant hostelSeatAllocationAndVacant = await seatAllocationAndVacantRepository.GetAsync((long)model.Id);
                HostelSeatAllocationAndVacant oldHostelSeatAllocationAndVacant = HistoryDetector.CloneObject<HostelSeatAllocationAndVacant>(hostelSeatAllocationAndVacant);
                if (hostelSeatAllocationAndVacant != null)
                {
                    bool isChanges = false;
                    hostelSeatAllocationAndVacant.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    hostelSeatAllocationAndVacant.HostelId = model.HostelId;
                    hostelSeatAllocationAndVacant.AllocationAndVacantDate = model.AllocationAndVacantDate;
                    hostelSeatAllocationAndVacant.AllocationAndVacanDetails = JsonConvert.SerializeObject(model.AllocationAndVacanDetails);
                    hostelSeatAllocationAndVacant.IsAllowcation = model.IsAllowcation;
                    hostelSeatAllocationAndVacant.Note = model.Note;

                    hostelSeatAllocationAndVacant = HistoryDetector.ObjectChangeDetector<HostelSeatAllocationAndVacant>
                        (oldHostelSeatAllocationAndVacant, hostelSeatAllocationAndVacant, token, out isChanges);
                    if (isChanges)
                    {
                        HostelSeatAllocationAndVacant result = await seatAllocationAndVacantRepository.UpdateAsync(hostelSeatAllocationAndVacant);
                        response.ResponseObj = result;
                        response.Message = "Hostel Seat Allocation And Vacant Updated Successfully";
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
                response.Message = "Failed To Update Hostel Seat Allocation And Vacant Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHostelSeatAllocationAndVacant(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HostelSeatAllocationAndVacant hostelSeatAllocationAndVacant = await seatAllocationAndVacantRepository.GetAsync(id);
                    if (hostelSeatAllocationAndVacant != null && DataController.IsReturnable(hostelSeatAllocationAndVacant, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HostelSeatAllocationAndVacant>(hostelSeatAllocationAndVacant, "HostelSeatAllocationAndVacantId"))
                        {
                            List<SeatDistributionViewModel> seatDistribution = JsonConvert.DeserializeObject<List<SeatDistributionViewModel>>(hostelSeatAllocationAndVacant.AllocationAndVacanDetails);
                            HostelName hostel = await hostelRepository.GetAsync(hostelSeatAllocationAndVacant.HostelId);
                            List<FloorWithRoomViewModel> floorWithRoomDetails = JsonConvert.DeserializeObject
                                <List<FloorWithRoomViewModel>>(hostel.FloorWithRoom);
                            foreach (SeatDistributionViewModel item in seatDistribution)
                            {
                                floorWithRoomDetails.ForEach(w => w.RoomWithSeat.SelectMany(z => z.Seats.Where(e => e.SeatId == item.SeatId).ToList().Select(i => { i.BoarderId = 0; return i; }).ToList()).ToList());
                            }
                            using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                            {
                                await seatAllocationAndVacantRepository.DeleteAsync(hostelSeatAllocationAndVacant);
                                hostel.ObjFloorWithRoom = floorWithRoomDetails;
                                await hostelRepository.UpdateAsync(hostel);
                                response.Message = "Hostel Seat Allocation And Vacant Deleted Successfully";
                                response.StatusCode = (byte)StatusCode.Success;
                                response.ResponseObj = hostelSeatAllocationAndVacant;
                                scope.Complete();
                            }

                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hostel Seat Allocation And Vacant";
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
        public async Task<ResponseMessage> SearchHostelSeatAllocationAndVacant(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HostelSeatAllocationAndVacant hostelSeatAllocationAndVacant = await seatAllocationAndVacantRepository.GetAsync(id);
                    if (hostelSeatAllocationAndVacant != null && DataController.IsReturnable(hostelSeatAllocationAndVacant, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hostelSeatAllocationAndVacant;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HostelSeatAllocationAndVacant> hostelSeatAllocationAndVacants = await DataController.GetDataList<HostelSeatAllocationAndVacant>(token);
                    if (hostelSeatAllocationAndVacants.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hostelSeatAllocationAndVacants;
                    }
                    else
                    {
                        response.Message = "Not found any Hostel Seat Allocation And Vacant";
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

        public async Task<ResponseMessage> SearchHostelSeatAllocationAndVacantForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                var setting = new { isAllocation = true, tableDataOptions = new TableDataOptions() };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, setting.GetType());
                bool isAllocation = (bool)searchKey.isAllocation;
                string data = JsonConvert.SerializeObject(searchKey.tableDataOptions);
                List<HostelSeatAllocationAndVacantDetailsViewModel> hostelSeatAllocationAndVacantViewModels = new List<HostelSeatAllocationAndVacantDetailsViewModel>();
                (List<HostelSeatAllocationAndVacant> hostelSeatAllocationAndVacants, long count) = await TableDataProvider.GetTableData2<HostelSeatAllocationAndVacant>(data, token,
                    x => x.IsAllowcation == isAllocation);
                if (hostelSeatAllocationAndVacants.Count > 0)
                {
                    foreach (HostelSeatAllocationAndVacant hostelSeatAllocationAndVacant in hostelSeatAllocationAndVacants)
                    {
                        List<SeatDistributionViewModel> seatDistributions = JsonConvert.DeserializeObject<List<SeatDistributionViewModel>>(hostelSeatAllocationAndVacant.AllocationAndVacanDetails);
                        HostelSeatAllocationAndVacantDetailsViewModel hostelSeatAllocationAndVacantViewModel = new HostelSeatAllocationAndVacantDetailsViewModel
                        {
                            Id = hostelSeatAllocationAndVacant.Id,
                            InstituteId = hostelSeatAllocationAndVacant.InstituteId,
                            CampusId = hostelSeatAllocationAndVacant.CampusId,
                            HostelSeatAllocationAndVacantNo = hostelSeatAllocationAndVacant.HostelSeatAllocationAndVacantNo,
                            HostelName = hostelRepository.Get(hostelSeatAllocationAndVacant.HostelId).Name,
                            AllocationAndVacantDate = hostelSeatAllocationAndVacant.AllocationAndVacantDate,
                            AllocationOrVacantDatestring = Formater.FormatDateddMMyyyy(hostelSeatAllocationAndVacant.AllocationAndVacantDate),
                            TotalBoarder = seatDistributions.Count,
                            StatusName = Formater.GetEnumValueDescription<Status>(hostelSeatAllocationAndVacant.Status),
                            Status = hostelSeatAllocationAndVacant.Status,
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(hostelSeatAllocationAndVacant, "HostelSeatAllocationAndVacantId")
                        };
                        hostelSeatAllocationAndVacantViewModels.Add(hostelSeatAllocationAndVacantViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hostelSeatAllocationAndVacantViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HostelSeatAllocationAndVacant>(request.Content, "Status", token),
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
                    HostelSeatAllocationAndVacant hostelSeatAllocationAndVacant = await seatAllocationAndVacantRepository.GetAsync(id);
                    if (hostelSeatAllocationAndVacant != null)
                    {
                        HostelSeatAllocationAndVacantDetailsViewModel hostelSeatAllocationAndVacantViewModel = new HostelSeatAllocationAndVacantDetailsViewModel
                        {
                            Id = hostelSeatAllocationAndVacant.Id,
                            HostelSeatAllocationAndVacantNo = hostelSeatAllocationAndVacant.HostelSeatAllocationAndVacantNo,
                            HostelName = hostelRepository.Get(hostelSeatAllocationAndVacant.HostelId).Name,
                            AllocationAndVacantDate = hostelSeatAllocationAndVacant.AllocationAndVacantDate,
                            AllocationOrVacantDatestring = Formater.FormatDateddMMyyyy(hostelSeatAllocationAndVacant.AllocationAndVacantDate),
                            StatusName = Formater.GetEnumValueDescription<Status>(hostelSeatAllocationAndVacant.Status)
                        };
                        List<HostelBoarderDetailsModel> hostelBoarderDetailsModels = new List<HostelBoarderDetailsModel>();
                        List<SeatDistributionViewModel> seatDistributions = JsonConvert.DeserializeObject<List<SeatDistributionViewModel>>(hostelSeatAllocationAndVacant.AllocationAndVacanDetails);
                        foreach (var item in seatDistributions)
                        {
                            HostelBoarder hostelBoarder = await hostelBoarderRepository.GetAsync(item.BoarderId);
                            HostelName hostel = await hostelRepository.GetAsync(hostelSeatAllocationAndVacant.HostelId);
                            List<FloorWithRoomViewModel> floorWithRoomDetails = JsonConvert.DeserializeObject
                                <List<FloorWithRoomViewModel>>(hostel.FloorWithRoom);
                            SeatViewModel seatDetails = floorWithRoomDetails.SelectMany(x =>
                            x.RoomWithSeat.SelectMany(e => e.Seats).Where(s => s.SeatId == item.SeatId)).FirstOrDefault();
                            HostelBoarderDetailsModel hostelBoarderDetailsModel = new HostelBoarderDetailsModel()
                            {
                                BoarderNo = hostelBoarder.HostelBoarderNo,
                                BoarderName = hostelBoarder.BoarderName,
                                BoarderTypeName = Formater.GetEnumValueDescription<PersonType>(hostelBoarder.BoarderTypeId),
                                EnrollmentDateString = Formater.FormatDateddMMyyyy(hostelBoarder.EnrollmentDate),
                                SeatNo = seatDetails.SeatName
                            };
                            hostelBoarderDetailsModels.Add(hostelBoarderDetailsModel);
                        }
                        hostelSeatAllocationAndVacantViewModel.hostelBoarderDetails = hostelBoarderDetailsModels;
                        hostelSeatAllocationAndVacantViewModel.ActionHistory =
                            await HistoryDetector.GetHistory(hostelSeatAllocationAndVacant.ActionHistory, accessToken);
                        response.ResponseObj = hostelSeatAllocationAndVacantViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hostel Seat Allocation And Vacant";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                bool isAllocation = JsonConvert.DeserializeObject<bool>(request.Content);
                List<HostelAddDataModel> lstHostel = new List<HostelAddDataModel>();
                List<HostelName> hostels = await DataController.GetActiveDataListAsync<HostelName>(token);
                foreach (var hostel in hostels)
                {
                    List<FloorWithRoomViewModel> floorWithRoomDetails = JsonConvert.DeserializeObject
                           <List<FloorWithRoomViewModel>>(hostel.FloorWithRoom);
                    List<long> hostelExistBoarderId = floorWithRoomDetails.SelectMany(x =>
                    x.RoomWithSeat.SelectMany(e => e.Seats).Where(s => s.BoarderId != 0)).Select(c => c.BoarderId).ToList();
                    List<HostelBoarder> hostelBoarders = await hostelBoarderRepository.FilterListAsync(x =>
                    x.HostelId == hostel.Id && x.Status == (byte)Status.Active);
                    List<BoarderInfoModel> boarderInfoModels = new List<BoarderInfoModel>();
                    List<SeatViewModel> seatDetails = new List<SeatViewModel>();

                    if (isAllocation == true)
                    {
                        foreach (HostelBoarder boarder in hostelBoarders)
                        {
                            if (!(hostelExistBoarderId.Contains(boarder.Id)))
                            {
                                BoarderInfoModel boarderInfoModel = new BoarderInfoModel()
                                {
                                    BoarderId = boarder.Id,
                                    SeatId = 0,
                                    BoarderName = boarder.BoarderName
                                };
                                boarderInfoModels.Add(boarderInfoModel);
                            }
                        }
                        seatDetails = floorWithRoomDetails.SelectMany(x =>
                            x.RoomWithSeat.SelectMany(e => e.Seats).Where(s => s.BoarderId == 0)).ToList();
                    }
                    else
                    {
                        foreach (HostelBoarder boarder in hostelBoarders)
                        {
                            if (hostelExistBoarderId.Contains(boarder.Id))
                            {
                                var borderWithSeat = floorWithRoomDetails.SelectMany(x =>
                                    x.RoomWithSeat.SelectMany(e => e.Seats).Where(s => s.BoarderId == boarder.Id)).FirstOrDefault();
                                BoarderInfoModel boarderInfoModel = new BoarderInfoModel()
                                {
                                    BoarderId = boarder.Id,
                                    SeatId = borderWithSeat.SeatId,
                                    BoarderName = boarder.BoarderName
                                };
                                boarderInfoModels.Add(boarderInfoModel);
                            }
                        }
                        seatDetails = floorWithRoomDetails.SelectMany(x =>
                            x.RoomWithSeat.SelectMany(e => e.Seats).Where(s => s.BoarderId >= 0)).ToList();
                    }
                    HostelAddDataModel hostelAddData = new HostelAddDataModel
                    {
                        HostelId = hostel.Id,
                        HostelName = hostel.Name,
                        AvailableSeat = seatDetails,
                        HostelBoarder = boarderInfoModels
                    };
                    lstHostel.Add(hostelAddData);
                }
                response.ResponseObj = lstHostel;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
