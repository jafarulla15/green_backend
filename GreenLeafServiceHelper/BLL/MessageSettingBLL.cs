using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelper
{
    public class MessageSettingBLL
    {
        private readonly IRepository<MessageSetting> messageSettingRepository;
        private readonly IRepository<MessageApiSetting> messageApiSettingRepository;
        private readonly IRepository<Campus> campusRepository;
        AuditLog auditLog = new AuditLog();
        public MessageSettingBLL(IRepository<MessageSetting> messageSettingRepository, IRepository<MessageApiSetting> messageApiSettingRepository,
            IRepository<Campus> campusRepository)
        {
            this.messageSettingRepository = messageSettingRepository;
            this.messageApiSettingRepository = messageApiSettingRepository;
            this.campusRepository = campusRepository;
        }
        public async Task<ResponseMessage> SaveMessageSetting(RequestMessage requestMessage, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                var setting = new { campusId = 0, models = new List<MessageSettingAddViewModel>() };
                dynamic data = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                List<MessageSettingAddViewModel> models = data.models;

                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<MessageSetting>
                    (await messageSettingRepository.GetAsync(), data.campusId > 0 ?
                    (long)data.campusId : token.CampusID, token.InstituteID);
                MessageSetting messageSetting = new MessageSetting()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = data.campusId,
                    MessageSettingNo = codeAndId.No,
                    Status = (byte)Status.Active
                };
                List<MessageSettingSaveViewModel> messageSettings = new List<MessageSettingSaveViewModel>();
                foreach (var table in models)
                {
                    MessageSettingSaveViewModel messageSettingSaveViewModel = new MessageSettingSaveViewModel
                    {
                        TableName = table.TableName
                    };
                    (messageSetting, table.ActionName) = HistoryDetector.DetectChangesOnRowAction<MessageSetting>("Create", messageSetting, token);
                    foreach (var action in table.Actions)
                    {
                        MessageSettingActionsViewModel actionsViewModel = new MessageSettingActionsViewModel
                        {
                            ActionId = action.Action.Id
                        };
                        foreach (var mobile in action.Mobiles)
                        {
                            if (mobile.IsChecked)
                            {
                                MessageSendToWhomViewModel messageSendToWhom = new MessageSendToWhomViewModel
                                {
                                    Message = mobile.DefaultMessage ? "" : mobile.Message,
                                    Property = mobile.PropertyName,
                                    DefaultMessage = mobile.DefaultMessage
                                };
                                actionsViewModel.SendToWhom.Add(messageSendToWhom);
                            }
                        }
                        if (actionsViewModel.SendToWhom.Count > 0)
                            messageSettingSaveViewModel.Actions.Add(actionsViewModel);
                    }
                    if (messageSettingSaveViewModel.Actions.Count > 0)
                        messageSettings.Add(messageSettingSaveViewModel);
                }
                if (messageSettings.Count > 0)
                {
                    messageSetting.Settings = JsonConvert.SerializeObject(messageSettings);
                    await messageSettingRepository.AddAsync(messageSetting);
                    auditLog.Action = "Message Setting:Create record with id " + messageSetting.Id;
                    auditLog.Result = "Success";
                    response.Message = "Message setting created successfully";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Unable to fetch data.";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateMessageSetting(RequestMessage requestMessage, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                var setting = new { id = 0, models = new List<MessageSettingAddViewModel>() };
                dynamic data = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                List<MessageSettingAddViewModel> models = data.models;
                MessageSetting messageSetting = await messageSettingRepository.GetAsync((long)data.id);

                MessageSetting oldMessageSetting = HistoryDetector.CloneObject<MessageSetting>(messageSetting);
                List<MessageSettingSaveViewModel> messageSettings = new List<MessageSettingSaveViewModel>();
                foreach (var table in models)
                {
                    MessageSettingSaveViewModel messageSettingSaveViewModel = new MessageSettingSaveViewModel
                    {
                        TableName = table.TableName
                    };

                    foreach (var action in table.Actions)
                    {
                        MessageSettingActionsViewModel actionsViewModel = new MessageSettingActionsViewModel
                        {
                            ActionId = action.Action.Id
                        };
                        foreach (var mobile in action.Mobiles)
                        {
                            if (mobile.IsChecked)
                            {
                                MessageSendToWhomViewModel messageSendToWhom = new MessageSendToWhomViewModel
                                {
                                    Message = mobile.DefaultMessage ? "" : mobile.Message,
                                    Property = mobile.PropertyName,
                                    DefaultMessage = mobile.DefaultMessage
                                };
                                actionsViewModel.SendToWhom.Add(messageSendToWhom);
                            }
                        }
                        if (actionsViewModel.SendToWhom.Count > 0)
                            messageSettingSaveViewModel.Actions.Add(actionsViewModel);
                    }
                    if (messageSettingSaveViewModel.Actions.Count > 0)
                        messageSettings.Add(messageSettingSaveViewModel);
                }
                if (messageSettings.Count > 0)
                {
                    messageSetting.Settings = JsonConvert.SerializeObject(messageSettings);
                    messageSetting = HistoryDetector.ObjectChangeDetector<MessageSetting>
                        (oldMessageSetting, messageSetting, token, out bool isChanges, auditLog);
                    if (isChanges)
                    {
                        await messageSettingRepository.UpdateAsync(messageSetting);
                        response.Message = "Message setting updated successfully";
                        auditLog.Result = "Success";
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Unable to fetch data.";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteMessageSetting(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    MessageSetting messageSetting = await messageSettingRepository.GetAsync(id);
                    if (messageSetting != null && DataController.IsReturnable(messageSetting, token))
                    {
                        await messageSettingRepository.DeleteAsync(messageSetting);
                        auditLog.Action = "Message Setting:Delete record with id " + messageSetting.Id;
                        auditLog.Result = "Success";
                        response.Message = "Message Setting Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = messageSetting;
                    }
                    else
                    {
                        response.Message = "Not found any Message Setting";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchMessageSettingForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<MessageSetting> messageSettings, long count) = await TableDataProvider.GetTableData2<MessageSetting>(request.Content, token);
                List<MessageSettingDetailsViewModel> messageSettingDetailsViewModels = new List<MessageSettingDetailsViewModel>();

                if (messageSettings.Count > 0)
                {
                    foreach (MessageSetting messageSetting in messageSettings)
                    {
                        MessageSettingDetailsViewModel messageSettingDetailsViewModel = new MessageSettingDetailsViewModel
                        {
                            Id = messageSetting.Id,
                            StatusName = Formater.GetEnumValueDescription<Status>(messageSetting.Status),
                            Status = messageSetting.Status,
                            MessageSettingNo = messageSetting.MessageSettingNo,
                            CampusName = messageSetting.CampusId > 0 ? campusRepository.Get(messageSetting.CampusId).CampusName : "For All",
                            CampusId = messageSetting.CampusId
                        };
                        List<MessageSettingSaveViewModel> tables = JsonConvert.DeserializeObject<List<MessageSettingSaveViewModel>>(messageSetting.Settings);
                        messageSettingDetailsViewModel.NumberOfTable = tables.Count;
                        foreach (var table in tables)
                        {
                            messageSettingDetailsViewModel.NumberOfAction += table.Actions.Count;
                        }
                        messageSettingDetailsViewModels.Add(messageSettingDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = messageSettingDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, MessageSetting>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<MessageSettingActionsViewModel> actions = new List<MessageSettingActionsViewModel>();
                dynamic keys = JsonConvert.DeserializeObject(request.Content);
                long? campusId = keys.campusId;
                long id = keys.id;
                MessageSetting messageSetting = null;
                if ((bool)keys.isUpdate)
                {
                    messageSetting = await messageSettingRepository.FilterOneAsync(x => x.CampusId == campusId
                        && x.InstituteId == token.InstituteID && id == x.Id);
                }
                else
                {
                    messageSetting = await messageSettingRepository.FilterOneAsync(x => x.CampusId == token.CampusID
                        && x.InstituteId == token.InstituteID);
                }
                if (messageSetting == null || (bool)keys.isUpdate)
                {
                    if (keys.id > 0)
                    {
                        if (messageSetting != null && DataController.IsReturnable(messageSetting, token))
                        {
                            campusId = messageSetting.CampusId;
                            List<MessageSettingSaveViewModel> tables = JsonConvert.DeserializeObject<List<MessageSettingSaveViewModel>>(messageSetting.Settings);
                            foreach (var table in tables)
                            {
                                actions.AddRange(table.Actions);
                            }
                        }
                        else
                        {
                            response.Message = "You can't update this data.";
                            response.StatusCode = (byte)StatusCode.Failed;
                            return response;
                        }
                    }
                    List<MessageSettingData> messageSettingData = MessageSettingDataStructure.GetMessageSettingDataStructure();

                    List<MessageSettingAddViewModel> models = new List<MessageSettingAddViewModel>();
                    foreach (var item in messageSettingData)
                    {
                        MessageSettingAddViewModel messageSettingAddViewModel = new MessageSettingAddViewModel
                        {
                            TableName = item.TableName
                        };
                        foreach (var action in item.ActionNames)
                        {
                            if (keys.id > 0)
                            {
                                var foundAction = actions.Find(x => x.ActionId == action.Id);
                                var sendToWhom = new List<string>();
                                if (foundAction != null)
                                    sendToWhom = foundAction.SendToWhom.Select(x => x.Property).ToList();
                                MessageSettingActionViewModel messageSettingActionViewModel = new MessageSettingActionViewModel
                                {
                                    Action = action,
                                    Mobiles = item.Mobiles.Select(e => new PropertyValue
                                    {
                                        Message = e.Message,
                                        DefaultMessage = e.DefaultMessage,
                                        PropertyName = e.PropertyName,
                                        NameToShow = e.NameToShow,
                                        IsChecked = sendToWhom.Contains(e.PropertyName)
                                    }).ToList()
                                };
                                messageSettingAddViewModel.Actions.Add(messageSettingActionViewModel);
                            }
                            else
                            {
                                MessageSettingActionViewModel messageSettingActionViewModel = new MessageSettingActionViewModel
                                {
                                    Action = action,
                                    Mobiles = item.Mobiles
                                };
                                messageSettingAddViewModel.Actions.Add(messageSettingActionViewModel);
                            }
                        }
                        models.Add(messageSettingAddViewModel);
                    }
                    response.ResponseObj = new { models = models, campusId = campusId, isUpdate = keys.isUpdate };
                }
                else
                {
                    response.Message = "This campus has already a message setting.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
