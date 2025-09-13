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
    public class HotelAgentBLL
    {
        private readonly IRepository<HotelAgent> hotelAgentRepository;
        public HotelAgentBLL(IRepository<HotelAgent> hotelAgentRepository)
        {
            this.hotelAgentRepository = hotelAgentRepository;
        }
        public async Task<ResponseMessage> CreateHotelAgent(HotelAgentViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<HotelAgent>
                    (await hotelAgentRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                HotelAgent hotelAgent = new HotelAgent()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    HotelAgentNo = codeAndId.No,
                    AgentName = model.AgentName,
                    Email = model.Email,
                    NIDNumber = model.NIDNumber,
                    PassportNumber = model.PassportNumber,
                    ProfessionId = model.ProfessionId,
                    Phone = model.Phone,
                    Fax = model.Fax,
                    Address = model.Address,
                    Status = (byte)Status.Active,
                };
                (hotelAgent, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<HotelAgent>("Create", hotelAgent, token);
                HotelAgent result = await hotelAgentRepository.AddAsync(hotelAgent);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Hotel Agent Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Hotel Agent! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateHotelAgent(HotelAgentViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                HotelAgent hotelAgent = await hotelAgentRepository.GetAsync((long)model.Id);
                HotelAgent oldHotel = HistoryDetector.CloneObject<HotelAgent>(hotelAgent);
                if (hotelAgent != null)
                {
                    bool isChanges = false;
                    hotelAgent.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    hotelAgent.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;

                    hotelAgent.AgentName = model.AgentName;
                    hotelAgent.Email = model.Email;
                    hotelAgent.NIDNumber = model.NIDNumber;
                    hotelAgent.PassportNumber = model.PassportNumber;
                    hotelAgent.ProfessionId = model.ProfessionId;
                    hotelAgent.Phone = model.Phone;
                    hotelAgent.Fax = model.Fax;
                    hotelAgent.Address = model.Address;

                    hotelAgent = HistoryDetector.ObjectChangeDetector<HotelAgent>(oldHotel, hotelAgent, token, out isChanges);
                    if (isChanges)
                    {
                        HotelAgent result = await hotelAgentRepository.UpdateAsync(hotelAgent);
                        response.ResponseObj = result;
                        response.Message = "Hotel Agent Updated Successfully";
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
                response.Message = "Failed To Update Hotel Agent Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteHotelAgent(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelAgent hotelAgent = await hotelAgentRepository.GetAsync(id);
                    if (hotelAgent != null && DataController.IsReturnable(hotelAgent, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<HotelAgent>(hotelAgent, "HotelId"))
                        {

                            await hotelAgentRepository.DeleteAsync(hotelAgent);
                            response.Message = "Hotel Agent Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = hotelAgent;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Agent";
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
        public async Task<ResponseMessage> SearchHotelAgent(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    HotelAgent hotelAgent = await hotelAgentRepository.GetAsync(id);
                    if (hotelAgent != null && DataController.IsReturnable(hotelAgent, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelAgent;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<HotelAgent> hotelAgents = await DataController.GetDataList<HotelAgent>(token);
                    if (hotelAgents.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = hotelAgents;
                    }
                    else
                    {
                        response.Message = "Not found any Hotel Agent";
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

        public async Task<ResponseMessage> SearchHotelAgentForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<HotelAgentDetailsViewModel> hotelAgentDetailsViewModels = new List<HotelAgentDetailsViewModel>();
                (List<HotelAgent> hotelAgents, long count) = await TableDataProvider.GetTableData2<HotelAgent>(request.Content, token);
                if (hotelAgents.Count > 0)
                {
                    foreach (HotelAgent hotelAgent in hotelAgents)
                    {
                        HotelAgentDetailsViewModel hotelAgentDetailsViewModel = new HotelAgentDetailsViewModel
                        {
                            Id = hotelAgent.Id,
                            InstituteId = hotelAgent.InstituteId,
                            CampusId = hotelAgent.CampusId,
                            HotelAgentNo = hotelAgent.HotelAgentNo,
                            AgentName = hotelAgent.AgentName,
                            Phone = hotelAgent.Phone,
                            Email = hotelAgent.Email,
                            PassportNumber = hotelAgent.PassportNumber,
                            NIDNumber = hotelAgent.NIDNumber,
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelAgent.Status),
                            Status = hotelAgent.Status
                        };
                        hotelAgentDetailsViewModels.Add(hotelAgentDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = hotelAgentDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, HotelAgent>(request.Content, "Status", token)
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
                    HotelAgent hotelAgent = await hotelAgentRepository.GetAsync(id);
                    if (hotelAgent != null)
                    {
                        string content = JsonConvert.SerializeObject((byte)CommonData.lstProfessions);
                        CommonDataListViewModel profession = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);
                        HotelAgentDetailsViewModel hotelAgentDetailsViewModel = new HotelAgentDetailsViewModel
                        {
                            Id = hotelAgent.Id,
                            HotelAgentNo = hotelAgent.HotelAgentNo,
                            AgentName = hotelAgent.AgentName,
                            Phone = hotelAgent.Phone,
                            Email = hotelAgent.Email,
                            PassportNumber = hotelAgent.PassportNumber,
                            NIDNumber = hotelAgent.NIDNumber,
                            ProfessionName = profession.lstProfessions.Find(x => x.Id == hotelAgent.ProfessionId).ProfessionName,
                            ActionHistory = await HistoryDetector.GetHistory(hotelAgent.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(hotelAgent.Status)
                        };
                        response.ResponseObj = hotelAgentDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Hotel Agent";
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
