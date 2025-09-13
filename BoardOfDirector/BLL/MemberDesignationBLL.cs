using BoardOfDirector.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace BoardOfDirector.BLL
{
    public class MemberDesignationBLL
    {
        private readonly IRepository<MemberDesignation> memberDesignationRepository;
        public MemberDesignationBLL(IRepository<MemberDesignation> memberDesignationRepository)
        {
            this.memberDesignationRepository = memberDesignationRepository;
        }
        public async Task<ResponseMessage> CreateMemberDesignation(MemberDesignationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<MemberDesignation>
                    (await memberDesignationRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId :
                    token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                MemberDesignation memberDesignation = new MemberDesignation();
                memberDesignation.Id = codeAndId.Id + 1;
                memberDesignation.InstituteId = token.InstituteID;
                memberDesignation.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                memberDesignation.MemberDesignationNo = codeAndId.No;
                memberDesignation.DesignationName = model.DesignationName;
                memberDesignation.Status = (byte)Status.Active;
                (memberDesignation, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<MemberDesignation>("Create", memberDesignation, token);
                MemberDesignation result = await memberDesignationRepository.AddAsync(memberDesignation);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Member Designation Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Member Designation! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateMemberDesignation(MemberDesignationViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                MemberDesignation memberDesignation = await memberDesignationRepository.GetAsync((long)model.Id);
                MemberDesignation oldMemberDesignation = HistoryDetector.CloneObject<MemberDesignation>(memberDesignation);
                if (memberDesignation != null)
                {
                    bool isChanges = false;
                    memberDesignation.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    memberDesignation.DesignationName = model.DesignationName;

                    memberDesignation = HistoryDetector.ObjectChangeDetector<MemberDesignation>(oldMemberDesignation, memberDesignation, token, out isChanges);
                    if (isChanges)
                    {
                        MemberDesignation result = await memberDesignationRepository.UpdateAsync(memberDesignation);
                        response.ResponseObj = result;
                        response.Message = "Member Designation Updated Successfully";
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
                response.Message = "Failed To Update Member Designation Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteMemberDesignation(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    MemberDesignation memberDesignation = await memberDesignationRepository.GetAsync(id);
                    if (memberDesignation != null)
                    {
                        await memberDesignationRepository.DeleteAsync(memberDesignation);
                        response.Message = "Member Designation Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = memberDesignation;
                    }
                    else
                    {
                        response.Message = "Not found any Member Designation";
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
        public async Task<ResponseMessage> SearchMemberDesignation(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    MemberDesignation memberDesignation = await memberDesignationRepository.GetAsync(id);
                    if (memberDesignation != null && DataController.IsReturnable(memberDesignation, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = memberDesignation;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<MemberDesignation> memberDesignations = await DataController.GetDataList<MemberDesignation>(token);
                    if (memberDesignations.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = memberDesignations;
                    }
                    else
                    {
                        response.Message = "Not found any Member Designation";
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

        public async Task<ResponseMessage> searchMemberDesignationForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<MemberDesignation> memberDesignations, long count) = await TableDataProvider.GetTableData2<MemberDesignation>(request.Content, token);
                List<MemberDesignationDetailsViewModel> memberDesignationDetailsViewModels = new List<MemberDesignationDetailsViewModel>();
                if (memberDesignations.Count > 0)
                {
                    foreach (MemberDesignation memberDesignation in memberDesignations)
                    {
                        MemberDesignationDetailsViewModel memberDesignationDetailsViewModel = new MemberDesignationDetailsViewModel
                        {
                            Id = memberDesignation.Id,
                            MemberDesignationNo = memberDesignation.MemberDesignationNo,
                            DesignationName = memberDesignation.DesignationName,
                            InstituteId = memberDesignation.InstituteId,
                            CampusId = memberDesignation.CampusId,
                            Status = memberDesignation.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(memberDesignation.Status)
                        };
                        memberDesignationDetailsViewModels.Add(memberDesignationDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = memberDesignationDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, MemberDesignation>(request.Content, "Status", token)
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
                    MemberDesignation memberDesignation = await memberDesignationRepository.GetAsync(id);

                    if (memberDesignation != null)
                    {
                        MemberDesignationDetailsViewModel memberDesignationViewModel = new MemberDesignationDetailsViewModel
                        {
                            MemberDesignationNo = memberDesignation.MemberDesignationNo,
                            DesignationName = memberDesignation.DesignationName,
                            ActionHistory = await HistoryDetector.GetHistory(memberDesignation.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(memberDesignation.Status)
                        };
                        response.ResponseObj = memberDesignationViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Member Designation";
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
