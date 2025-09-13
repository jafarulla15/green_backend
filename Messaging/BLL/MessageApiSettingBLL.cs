using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Messaging.Common;
using Newtonsoft.Json;

namespace Messaging.BLL
{
    public class MessageApiSettingBLL
    {
        private readonly IRepository<MessageApiSetting> messageApiSettingRepository;
        public MessageApiSettingBLL(IRepository<MessageApiSetting> messageApiSettingRepository)
        {
            this.messageApiSettingRepository = messageApiSettingRepository;
        }
        public async Task<ResponseMessage> CreateMessageApiSetting(MessageApiSettingViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<MessageApiSetting>
                    (await messageApiSettingRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                MessageApiSetting messageApiSetting = new MessageApiSetting()
                {
                    ApiToken = model.ApiToken,
                    CampusId = (long)model.CampusId,
                    InstituteId = (long)model.InstituteId,
                    Id = codeAndId.Id + 1,
                    MessageApiSettingNo = codeAndId.No,
                    Sid = model.Sid,
                    Status = (byte)Status.Active
                };
                (messageApiSetting, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<MessageApiSetting>("Create", messageApiSetting, token);
                MessageApiSetting result = await messageApiSettingRepository.AddAsync(messageApiSetting);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Message Api Setting Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Message Api Setting! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateMessageApiSetting(MessageApiSettingViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                MessageApiSetting messageApiSetting = await messageApiSettingRepository.GetAsync(model.Id);
                MessageApiSetting oldMessageApiSetting = HistoryDetector.CloneObject<MessageApiSetting>(messageApiSetting);
                if (messageApiSetting != null)
                {
                    bool isChanges = false;
                    messageApiSetting.ApiToken = model.ApiToken;
                    messageApiSetting.RemainingQty = model.RemainingQty;
                    messageApiSetting.Sid = model.Sid;
                    messageApiSetting.CampusId = (long)model.CampusId;
                    messageApiSetting.InstituteId = (long)model.InstituteId;

                    messageApiSetting = HistoryDetector.ObjectChangeDetector<MessageApiSetting>
                        (oldMessageApiSetting, messageApiSetting, token, out isChanges);
                    if (isChanges)
                    {
                        MessageApiSetting result = await messageApiSettingRepository.UpdateAsync(messageApiSetting);
                        response.ResponseObj = result;
                        response.Message = "Message Api Setting Updated Successfully";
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Message Api Setting Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteMessageApiSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    MessageApiSetting messageApiSetting = await messageApiSettingRepository.GetAsync(id);
                    if (messageApiSetting != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<MessageApiSetting>(messageApiSetting))
                        {
                            await messageApiSettingRepository.DeleteAsync(messageApiSetting);
                            response.Message = "Message Api Setting Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = messageApiSetting;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Message Api Setting";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchMessageApiSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    MessageApiSetting messageApiSetting = await messageApiSettingRepository.GetAsync(id);
                    if (messageApiSetting != null && DataController.IsReturnable(messageApiSetting, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = messageApiSetting;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<AcademicYear> academicYears = await DataController.GetDataList<AcademicYear>(token);
                    if (academicYears.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = academicYears;
                    }
                    else
                    {
                        response.Message = "Not found any message api setting";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

        public async Task<ResponseMessage> searchMessageApiSettingForTable(RequestMessage request, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<MessageApiSetting> messageApiSettings, long count) = await TableDataProvider.GetTableData2<MessageApiSetting>(request.Content, token);
                List<MessageApiSettingDetailsViewModel> messageApiSettingViewModels = new List<MessageApiSettingDetailsViewModel>();
                if (messageApiSettings.Count > 0)
                {
                    List<InstituteDetailsViewModel> institutes = await ApiHelper.ApiPostAsync<List<InstituteDetailsViewModel>>("0", "Institute/search", accessToken);
                    foreach (MessageApiSetting messageApiSetting in messageApiSettings)
                    {
                        MessageApiSettingDetailsViewModel messageApiSettingViewModel = new MessageApiSettingDetailsViewModel
                        {
                            Id = messageApiSetting.Id,
                            ApiToken = messageApiSetting.ApiToken,
                            CampusId = messageApiSetting.CampusId,
                            InstituteId = messageApiSetting.InstituteId,
                            RemainingQty = messageApiSetting.RemainingQty,
                            Sid = messageApiSetting.Sid,
                            MessageApiSettingNo = messageApiSetting.MessageApiSettingNo,
                            StatusName = Formater.GetEnumValueDescription<Status>(messageApiSetting.Status),
                            InstituteName = institutes.Find(x => x.Id == messageApiSetting.InstituteId).InstituteName,
                            Status = messageApiSetting.Status
                        };
                        messageApiSettingViewModels.Add(messageApiSettingViewModel);
                    }
                    response.ResponseObj = new
                    {
                        data = messageApiSettingViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, MessageApiSetting>(request.Content, "Status", token)
                    };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Message Api Setting";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    MessageApiSetting messageApiSetting = await messageApiSettingRepository.GetAsync(id);

                    if (messageApiSetting != null && DataController.IsReturnable(messageApiSetting, token))
                    {
                        MessageApiSettingViewModel messageApiSettingViewModel = new MessageApiSettingViewModel
                        {
                            RemainingQty = messageApiSetting.RemainingQty,
                            Sid = messageApiSetting.Sid,
                            ApiToken = messageApiSetting.ApiToken,
                            CampusId = messageApiSetting.CampusId,
                            Id = messageApiSetting.Id,
                            InstituteId = messageApiSetting.InstituteId
                        };
                        response.ResponseObj = messageApiSettingViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Message Api Setting";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                List<MessageApiSetting> messageApiSettings = await messageApiSettingRepository.GetAsync();
                MessageApiSetting messageApiSetting = null;
                if (id > 0)
                {
                    messageApiSetting = messageApiSettings.Find(x => x.Id == id);
                    messageApiSettings.Remove(messageApiSetting);
                }
                string content = JsonConvert.SerializeObject((byte)CommonData.lstCampuses + "," + (byte)CommonData.lstInstitute);
                CommonDataListViewModel commonDataList = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);

                List<Institute> institutes = commonDataList.lstInstitute.FindAll(x => x.Status == (byte)Status.Active);
                List<Campus> campuses = commonDataList.lstCampuses.FindAll(x => x.Status == (byte)Status.Active
                    && !messageApiSettings.Select(y => y.CampusId).Contains(x.Id));
                foreach (var institute in institutes)
                {
                    MessageApiSetting hasSettingForAll = messageApiSettings.Find(x => x.InstituteId == institute.Id && x.CampusId == 0);
                    if (hasSettingForAll == null || (messageApiSetting != null && messageApiSetting.InstituteId == institute.Id &&
                        messageApiSetting.CampusId == 0))
                    {
                        Campus campus = new Campus
                        {
                            Id = 0,
                            InstituteId = institute.Id,
                            CampusName = "For All"
                        };
                        campuses.Add(campus);
                    }
                }
                response.ResponseObj = new { institutes = institutes, campuses = campuses };
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
