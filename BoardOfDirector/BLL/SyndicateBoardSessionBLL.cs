using BoardOfDirector.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;

namespace BoardOfDirector.BLL
{
    public class SyndicateBoardSessionBLL
    {
        private readonly IRepository<SyndicateBoardSession> syndicateBoardSessionRepository;
        public SyndicateBoardSessionBLL(IRepository<SyndicateBoardSession> syndicateBoardSessionRepository)
        {
            this.syndicateBoardSessionRepository = syndicateBoardSessionRepository;
        }
        public async Task<ResponseMessage> CreateSyndicateBoardSession(SyndicateBoardSessionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<SyndicateBoardSession>
                    (await syndicateBoardSessionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                SyndicateBoardSession syndicateBoardSession = new SyndicateBoardSession();
                syndicateBoardSession.Id = codeAndId.Id + 1;
                syndicateBoardSession.SyndicateBoardSessionNo = codeAndId.No;
                syndicateBoardSession.InstituteId = token.InstituteID;
                syndicateBoardSession.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                syndicateBoardSession.SessionName = model.SessionName;
                syndicateBoardSession.StartDate = model.StartDate;
                syndicateBoardSession.EndDate = model.EndDate;
                syndicateBoardSession.Status = (byte)Status.Active;
                (syndicateBoardSession, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<SyndicateBoardSession>("Create", syndicateBoardSession, token);
                SyndicateBoardSession result = await syndicateBoardSessionRepository.AddAsync(syndicateBoardSession);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Syndicate Board Session Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Syndicate Board Session! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSyndicateBoardSession(SyndicateBoardSessionViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                SyndicateBoardSession syndicateBoardSession = await syndicateBoardSessionRepository.GetAsync((long)model.Id);
                SyndicateBoardSession oldSyndicateBoardSession = HistoryDetector.CloneObject<SyndicateBoardSession>(syndicateBoardSession);
                if (syndicateBoardSession != null)
                {
                    syndicateBoardSession.CampusId = model.CampusId > 0 ? (long)model.CampusId : syndicateBoardSession.CampusId;
                    syndicateBoardSession.SessionName = model.SessionName;
                    syndicateBoardSession.StartDate = model.StartDate;
                    syndicateBoardSession.EndDate = model.EndDate;

                    syndicateBoardSession = HistoryDetector.ObjectChangeDetector<SyndicateBoardSession>
                        (oldSyndicateBoardSession, syndicateBoardSession, token, out bool isChanges);
                    if (isChanges)
                    {
                        SyndicateBoardSession result = await syndicateBoardSessionRepository.UpdateAsync(syndicateBoardSession);
                        response.ResponseObj = result;
                        response.Message = "Syndicate Board Session Updated Successfully";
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
                response.Message = "Failed To Update Syndicate Board Session Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteSyndicateBoardSession(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateBoardSession syndicateBoardSession = await syndicateBoardSessionRepository.GetAsync(id);
                    if (syndicateBoardSession != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<SyndicateBoardSession>(syndicateBoardSession))
                        {
                            await syndicateBoardSessionRepository.DeleteAsync(syndicateBoardSession);
                            response.Message = "Syndicate Board Session Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = syndicateBoardSession;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Board Session";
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
        public async Task<ResponseMessage> SearchSyndicateBoardSession(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateBoardSession syndicateBoardSession = await syndicateBoardSessionRepository.GetAsync(id);
                    if (syndicateBoardSession != null && DataController.IsReturnable(syndicateBoardSession, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicateBoardSession;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<SyndicateBoardSession> syndicateBoardSessions = await DataController.GetDataList<SyndicateBoardSession>(token);
                    if (syndicateBoardSessions.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicateBoardSessions;
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Board Session";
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

        public async Task<ResponseMessage> SearchSyndicateBoardSessionForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<SyndicateBoardSession> syndicateBoardSessions, long count) = await TableDataProvider.GetTableData2<SyndicateBoardSession>(request.Content, token);
                List<SyndicateBoardSessionDetailsViewModel> syndicateBoardSessionDetailsViewModels = new List<SyndicateBoardSessionDetailsViewModel>();
                if (syndicateBoardSessions.Count > 0)
                {
                    foreach (SyndicateBoardSession syndicateBoardSession in syndicateBoardSessions)
                    {
                        SyndicateBoardSessionDetailsViewModel syndicateBoardSessionDetailsViewModel = new SyndicateBoardSessionDetailsViewModel
                        {
                            Id = syndicateBoardSession.Id,
                            SyndicateBoardSessionNo = syndicateBoardSession.SyndicateBoardSessionNo,
                            SessionName = syndicateBoardSession.SessionName,
                            StartDate = syndicateBoardSession.StartDate,
                            EndDate = syndicateBoardSession.EndDate,
                            StartDateString = Formater.FormatDateddMMyyyy(syndicateBoardSession.StartDate),
                            EndDateString = Formater.FormatDateddMMyyyy(syndicateBoardSession.EndDate),
                            InstituteId = syndicateBoardSession.InstituteId,
                            CampusId = syndicateBoardSession.CampusId,
                            Status = syndicateBoardSession.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(syndicateBoardSession.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(syndicateBoardSession)
                        };
                        syndicateBoardSessionDetailsViewModels.Add(syndicateBoardSessionDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = syndicateBoardSessionDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, SyndicateBoardSession>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    SyndicateBoardSession syndicateBoardSession = await syndicateBoardSessionRepository.GetAsync(id);

                    if (syndicateBoardSession != null)
                    {
                        SyndicateBoardSessionDetailsViewModel syndicateBoardSessionViewModel = new SyndicateBoardSessionDetailsViewModel
                        {
                            Id = syndicateBoardSession.Id,
                            SessionName = syndicateBoardSession.SessionName,
                            StartDateString = Formater.FormatDateddMMyyyy(syndicateBoardSession.StartDate),
                            EndDateString = Formater.FormatDateddMMyyyy(syndicateBoardSession.EndDate),
                            ActionHistory = await HistoryDetector.GetHistory(syndicateBoardSession.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(syndicateBoardSession.Status)
                        };
                        response.ResponseObj = syndicateBoardSessionViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Syndicate Board Session";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<SyndicateBoardSession> syndicateBoardSessions = await DataController.GetDataList<SyndicateBoardSession>(token);

                syndicateBoardSessions = syndicateBoardSessions.Where(x => x.Status == (byte)Status.Active).ToList();
                syndicateBoardSessions = syndicateBoardSessions.OrderBy(x => x.EndDate).ToList();

                List<CampusesViewModel> campuses = await ApiHelper.ApiPostAsync<List<CampusesViewModel>>("0", "Campuses/search", accessToken);
                response.ResponseObj = new { lastSyndicateBoardSessions = syndicateBoardSessions.LastOrDefault(), campuses = campuses };
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
