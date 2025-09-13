using BoardOfDirector.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace BoardOfDirector.BLL
{
    public class SyndicateElectionBLL
    {
        private readonly IRepository<SyndicateElection> syndicateElectionRepository;
        public SyndicateElectionBLL(IRepository<SyndicateElection> syndicateElectionRepository)
        {
            this.syndicateElectionRepository = syndicateElectionRepository;
        }
        public async Task<ResponseMessage> CreateSyndicateElection(SyndicateElectionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<SyndicateElection>
                    (await syndicateElectionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                    token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                SyndicateElection syndicateElection = new SyndicateElection();
                syndicateElection.Id = codeAndId.Id + 1;
                syndicateElection.InstituteId = token.InstituteID;
                syndicateElection.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                syndicateElection.SyndicateElectionNo = codeAndId.No;
                syndicateElection.FinalVoterListPublicationDate = model.FinalVoterListPublicationDate;
                syndicateElection.ElectionDate = model.ElectionDate;
                syndicateElection.VotingTimeFrom = model.VotingTimeFrom;
                syndicateElection.VotingTimeTo = model.VotingTimeTo;
                syndicateElection.StartDateOfNominationSubmission = model.StartDateOfNominationSubmission;
                syndicateElection.EndDateOfNominationSubmission = model.EndDateOfNominationSubmission;
                syndicateElection.LastDateOfNominationWithdraw = model.LastDateOfNominationWithdraw;
                syndicateElection.Status = (byte)Status.Active;
                (syndicateElection, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<SyndicateElection>("Create", syndicateElection, token);
                SyndicateElection result = await syndicateElectionRepository.AddAsync(syndicateElection);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Syndicate Election Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Syndicate Election! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSyndicateElection(SyndicateElectionViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                SyndicateElection syndicateElection = await syndicateElectionRepository.GetAsync((long)model.Id);
                SyndicateElection oldSyndicateElection = HistoryDetector.CloneObject<SyndicateElection>(syndicateElection);
                if (syndicateElection != null)
                {
                    syndicateElection.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    syndicateElection.FinalVoterListPublicationDate = model.FinalVoterListPublicationDate;
                    syndicateElection.ElectionDate = model.ElectionDate;
                    syndicateElection.VotingTimeFrom = model.VotingTimeFrom;
                    syndicateElection.VotingTimeTo = model.VotingTimeTo;
                    syndicateElection.StartDateOfNominationSubmission = model.StartDateOfNominationSubmission;
                    syndicateElection.EndDateOfNominationSubmission = model.EndDateOfNominationSubmission;
                    syndicateElection.LastDateOfNominationWithdraw = model.LastDateOfNominationWithdraw;

                    syndicateElection = HistoryDetector.ObjectChangeDetector
                        (oldSyndicateElection, syndicateElection, token, out bool isChanges);
                    if (isChanges)
                    {
                        SyndicateElection result = await syndicateElectionRepository.UpdateAsync(syndicateElection);
                        response.ResponseObj = result;
                        response.Message = "Syndicate Election Updated Successfully";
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
                response.Message = "Failed To Update Syndicate Election Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteSyndicateElection(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateElection syndicateElection = await syndicateElectionRepository.GetAsync(id);
                    if (syndicateElection != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<SyndicateElection>(syndicateElection))
                        {
                            await syndicateElectionRepository.DeleteAsync(syndicateElection);
                            response.Message = "Syndicate Election Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = syndicateElection;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Election";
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
        public async Task<ResponseMessage> SearchSyndicateElection(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    SyndicateElection syndicateElection = await syndicateElectionRepository.GetAsync(id);
                    if (syndicateElection != null && DataController.IsReturnable(syndicateElection, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicateElection;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<SyndicateElection> syndicateElections = await DataController.GetDataList<SyndicateElection>(token);
                    if (syndicateElections.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = syndicateElections;
                    }
                    else
                    {
                        response.Message = "Not found any Syndicate Election";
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

        public async Task<ResponseMessage> searchSyndicateElectionForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                InstituteInfoViewModel model = JsonConvert.DeserializeObject<InstituteInfoViewModel>(request.Content);
                List<SyndicateElection> syndicateElections = await DataController.GetDataList<SyndicateElection>(token, model);
                List<SyndicateElectionDetailsViewModel> syndicateElectionDetailsViewModels = new List<SyndicateElectionDetailsViewModel>();
                if (syndicateElections.Count > 0)
                {
                    foreach (SyndicateElection syndicateElection in syndicateElections)
                    {
                        SyndicateElectionDetailsViewModel syndicateElectionDetailsViewModel = new SyndicateElectionDetailsViewModel
                        {
                            Id = syndicateElection.Id,
                            SyndicateElectionNo = syndicateElection.SyndicateElectionNo,
                            FinalVoterListPublicationDate = syndicateElection.FinalVoterListPublicationDate,
                            FinalVoterListPublicationDateString = Formater.FormatDateddMMyyyy(syndicateElection.FinalVoterListPublicationDate),
                            ElectionDate = syndicateElection.ElectionDate,
                            ElectionDateString = Formater.FormatDateddMMyyyy(syndicateElection.ElectionDate),
                            VotingTimeString = syndicateElection.VotingTimeFrom.ToString() + "-" + syndicateElection.VotingTimeTo,
                            InstituteId = syndicateElection.InstituteId,
                            CampusId = syndicateElection.CampusId,
                            Status = syndicateElection.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(syndicateElection.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(syndicateElection)
                        };
                        syndicateElectionDetailsViewModels.Add(syndicateElectionDetailsViewModel);
                    }
                    response.ResponseObj = syndicateElectionDetailsViewModels;
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Syndicate Election";
                }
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
                    SyndicateElection syndicateElection = await syndicateElectionRepository.GetAsync(id);

                    if (syndicateElection != null)
                    {
                        SyndicateElectionDetailsViewModel syndicateElectionViewModel = new SyndicateElectionDetailsViewModel
                        {
                            SyndicateElectionNo = syndicateElection.SyndicateElectionNo,
                            ActionHistory = await HistoryDetector.GetHistory(syndicateElection.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(syndicateElection.Status)
                        };
                        response.ResponseObj = syndicateElectionViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Syndicate Election";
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
