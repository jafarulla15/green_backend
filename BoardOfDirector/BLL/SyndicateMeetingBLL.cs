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
    public class SyndicateMeetingBLL
    {
        private readonly IRepository<SyndicateMeeting> syndicateMeetingRepository;

        public SyndicateMeetingBLL(IRepository<SyndicateMeeting> syndicateMeetingRepository)
        {
            this.syndicateMeetingRepository = syndicateMeetingRepository;
        }
        public async Task<ResponseMessage> CreateSyndicateMeeting(SyndicateMeetingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<SyndicateMeeting>
                    (await syndicateMeetingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                SyndicateMeeting syndicateMeeting = new SyndicateMeeting();
                syndicateMeeting.Id = codeAndId.Id + 1;
                syndicateMeeting.InstituteId = token.InstituteID;
                syndicateMeeting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                syndicateMeeting.SyndicateMeetingNo = codeAndId.No;
                syndicateMeeting.CallDate = model.CallDate;
                syndicateMeeting.MeetingDate = model.MeetingDate;
                syndicateMeeting.MeetingTime = model.MeetingTime;
                syndicateMeeting.MeetingLocation = model.MeetingLocation;
                syndicateMeeting.ObjAgendaWithDecision = model.AgendaWithDecision;
                syndicateMeeting.Status = (byte)SyndicateMeetingStatus.Saved;
                HistoryDetector.DetectChangesOnRowAction<SyndicateMeeting>("Create", syndicateMeeting, token);
                SyndicateMeeting result = await syndicateMeetingRepository.AddAsync(syndicateMeeting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Syndicate Meeting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Syndicate Meeting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSyndicateMeeting(SyndicateMeetingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                SyndicateMeeting syndicateMeeting = await syndicateMeetingRepository.GetAsync((long)model.Id);
                SyndicateMeeting oldSyndicateMeeting = HistoryDetector.CloneObject<SyndicateMeeting>(syndicateMeeting);
                if (syndicateMeeting != null)
                {
                    syndicateMeeting.Status = model.Status > 0 ? (byte)model.Status : syndicateMeeting.Status;
                    if (!string.IsNullOrEmpty(model.ActionName) && model.ActionName != "Agenda Decision Assign")
                    {
                        if (model.Status == (byte)SyndicateMeetingStatus.Called || model.Status == (byte)SyndicateMeetingStatus.Recalled)
                        {
                            syndicateMeeting.CallDate = DateTime.UtcNow;
                        }
                        (syndicateMeeting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<SyndicateMeeting>
                            (model.ActionName, syndicateMeeting, token);
                    }
                    else
                    {
                        syndicateMeeting.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        syndicateMeeting.CallDate = model.CallDate;
                        syndicateMeeting.MeetingDate = model.MeetingDate;
                        syndicateMeeting.MeetingTime = model.MeetingTime;
                        syndicateMeeting.MeetingLocation = model.MeetingLocation;
                        syndicateMeeting.NotifiedMember = model.NotifiedMember;
                        syndicateMeeting.ObjAgendaWithDecision = model.AgendaWithDecision;
                        if (!model.UpdateForVoteReason)
                        {
                            syndicateMeeting = HistoryDetector.ObjectChangeDetector<SyndicateMeeting>
                                (oldSyndicateMeeting, syndicateMeeting, token, out bool isChanges);
                        }
                    }
                    SyndicateMeeting result = await syndicateMeetingRepository.UpdateAsync(syndicateMeeting);
                    response.ResponseObj = await GetTableData(result, token);
                    response.Message = AppHelper.GetResponseMessage<SyndicateMeeting>(model.ActionName);
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Syndicate Meeting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteSyndicateMeeting(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateMeeting syndicateMeeting = await syndicateMeetingRepository.GetAsync(id);
                    if (syndicateMeeting != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<SyndicateMeeting>(syndicateMeeting))
                        {
                            await syndicateMeetingRepository.DeleteAsync(syndicateMeeting);
                            response.Message = "Syndicate Meeting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = syndicateMeeting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Meeting";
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
        public async Task<ResponseMessage> SearchSyndicateMeeting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateMeeting syndicateMeeting = await syndicateMeetingRepository.GetAsync(id);
                    if (syndicateMeeting != null && DataController.IsReturnable(syndicateMeeting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicateMeeting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<SyndicateMeeting> syndicateMeetings = await DataController.GetDataList<SyndicateMeeting>(token);
                    if (syndicateMeetings.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicateMeetings;
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Meeting";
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

        public async Task<ResponseMessage> searchSyndicateMeetingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<SyndicateMeeting> syndicateMeetings, long count) = await TableDataProvider.GetTableData2<SyndicateMeeting>(request.Content, token);
                List<SyndicateMeetingDetailsViewModel> syndicateMeetingDetailsViewModels = new List<SyndicateMeetingDetailsViewModel>();
                if (syndicateMeetings.Count > 0)
                {
                    foreach (SyndicateMeeting syndicateMeeting in syndicateMeetings)
                    {
                        syndicateMeetingDetailsViewModels.Add(await GetTableData(syndicateMeeting, token));
                    }
                }
                response.ResponseObj = new
                {
                    data = syndicateMeetingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<SyndicateMeetingStatus, SyndicateMeeting>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<SyndicateMeetingDetailsViewModel> GetTableData(SyndicateMeeting syndicateMeeting, UserAuthorization token)
        {
            List<SyndicateMember> syndicateMembers = await DataController.GetDataListWithExpression<SyndicateMember>(x =>
                       x.Status == (byte)SyndicateMemberStatus.Approved, token);
            SyndicateMeetingDetailsViewModel syndicateMeetingDetailsViewModel = new SyndicateMeetingDetailsViewModel
            {
                Id = syndicateMeeting.Id,
                SyndicateMeetingNo = syndicateMeeting.SyndicateMeetingNo,
                CallDate = syndicateMeeting.CallDate != null ? syndicateMeeting.CallDate : null,
                CallDateString = Formater.FormatDateddMMyyyy(syndicateMeeting.CallDate),
                MeetingDate = syndicateMeeting.MeetingDate,
                MeetingDateString = Formater.FormatDateddMMyyyy(syndicateMeeting.MeetingDate),
                MeetingTime = syndicateMeeting.MeetingTime,
                MeetingTimeString = Formater.FormatTime12Hour(syndicateMeeting.MeetingTime),
                MeetingLocation = syndicateMeeting.MeetingLocation,
                InstituteId = syndicateMeeting.InstituteId,
                CampusId = syndicateMeeting.CampusId,
                Status = syndicateMeeting.Status,
                StatusName = Formater.GetEnumValueDescription<SyndicateMeetingStatus>(syndicateMeeting.Status),
                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(syndicateMeeting),
                CreatedBy = syndicateMeeting.ObjActionHistory.CreatedBy,
                Actions = HistoryDetector.GetActionPerformer(syndicateMeeting.ActionHistory),
                //18 means syndicate member. See User Type table for details
                IsRowEditable = token.PersonId > 0 && syndicateMembers.Select(x => x.Id).ToList().Contains(token.PersonId) && token.PersonTypeId == 18
            };
            return syndicateMeetingDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    SyndicateMeeting syndicateMeeting = await syndicateMeetingRepository.GetAsync(id);
                    List<SyndicateMember> syndicateMembers = await DataController.GetDataListWithExpression<SyndicateMember>(x =>
                    x.Status == (byte)SyndicateMemberStatus.Approved, token);

                    List<UserViewModel> users = await ApiHelper.ApiPostAsync<List<UserViewModel>>("0", "User/search", accessToken);
                    if (syndicateMeeting != null)
                    {
                        SyndicateMeetingDetailsViewModel syndicateMeetingViewModel = new SyndicateMeetingDetailsViewModel
                        {
                            Id = syndicateMeeting.Id,
                            AgendaWithDecision = syndicateMeeting.ObjAgendaWithDecision,
                            SyndicateMeetingNo = syndicateMeeting.SyndicateMeetingNo,
                            CallDate = syndicateMeeting.CallDate != null ? (DateTime)syndicateMeeting.CallDate : null,
                            CallDateString = syndicateMeeting.CallDate != null ? Formater.FormatDateddMMyyyy(syndicateMeeting.CallDate) : null,
                            MeetingDate = syndicateMeeting.MeetingDate,
                            MeetingDateString = Formater.FormatDateddMMyyyy(syndicateMeeting.MeetingDate),
                            MeetingTime = syndicateMeeting.MeetingTime,
                            MeetingTimeString = Formater.FormatTime12Hour(syndicateMeeting.MeetingTime),
                            MeetingLocation = syndicateMeeting.MeetingLocation,
                            CalledByName = syndicateMeeting.ObjActionHistory.CalledBy != null ? users.Find(x => x.Id == syndicateMeeting.ObjActionHistory.CalledBy).FullName : null,
                            StatusName = Formater.GetEnumValueDescription<SyndicateMeetingStatus>(syndicateMeeting.Status),
                            IsRowEditable = token.PersonId > 0 && syndicateMembers.Select(x => x.Id).ToList().Contains(token.PersonId) && token.PersonTypeId == 18,
                            MemberCount = syndicateMembers.Count(),
                            ActionHistory = await HistoryDetector.GetHistory(syndicateMeeting.ActionHistory, accessToken)
                        };
                        response.ResponseObj = syndicateMeetingViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Syndicate Meeting";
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
