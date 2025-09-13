using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;
using System.Transactions;

namespace GreenLeafServiceHelper
{
    public class MessagePurchaseBLL
    {
        private readonly IRepository<MessagePurchase> messagePurchaseRepository;
        private readonly IRepository<User> userRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;
        private readonly IRepository<MessageApiSetting> messageApiSettingRepository;
        AuditLog auditLog = new AuditLog();
        public MessagePurchaseBLL(IRepository<MessagePurchase> messagePurchaseRepository, IRepository<User> userRepository,
            IRepository<Institute> instituteRepository, IRepository<Campus> campusRepository, IRepository<MessageApiSetting>
            messageApiSettingRepository)
        {
            this.messagePurchaseRepository = messagePurchaseRepository;
            this.userRepository = userRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
            this.messageApiSettingRepository = messageApiSettingRepository;
        }
        public async Task<ResponseMessage> CreateMessagePurchase(MessagePurchaseViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {

                var apiSetting = await messageApiSettingRepository.FilterOneAsync(x => x.InstituteId == model.InstituteId
                    && x.CampusId == model.CampusId);
                if (apiSetting != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<MessagePurchase>
                        (await messagePurchaseRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                    MessagePurchase messagePurchase = new MessagePurchase();
                    messagePurchase.Id = codeAndId.Id + 1;
                    messagePurchase.InstituteId = (long)model.InstituteId;
                    messagePurchase.CampusId = (long)model.CampusId;
                    messagePurchase.MessagePurchaseNo = codeAndId.No;
                    messagePurchase.PurchasedMessage = model.PurchasedMessage;
                    messagePurchase.Rate = model.Rate;
                    messagePurchase.Status = (byte)Status.Active;

                    apiSetting.RemainingQty += model.PurchasedMessage;
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        await messageApiSettingRepository.UpdateAsync(apiSetting);
                        (messagePurchase, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<MessagePurchase>("Create", messagePurchase, token);
                        MessagePurchase result = await messagePurchaseRepository.AddAsync(messagePurchase);
                        if (result != null)
                        {
                            transaction.Complete();
                            response.ResponseObj = result;
                            auditLog.Action = "Message Purchase:Create record with id " + result.Id;
                            auditLog.Result = "Success";
                            response.Message = "Message Purchase Created Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
                else
                {
                    response.Message = "Please create first api setting to purchase message.";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Message Purchase! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateMessagePurchase(MessagePurchaseViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                MessagePurchase messagePurchase = await messagePurchaseRepository.GetAsync((long)model.Id);
                MessagePurchase oldMessagePurchase = HistoryDetector.CloneObject<MessagePurchase>(messagePurchase);
                if (messagePurchase != null)
                {
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        bool isChanges = false;
                        var apiSetting = await messageApiSettingRepository.FilterOneAsync(x => x.InstituteId == messagePurchase.InstituteId
                            && x.CampusId == messagePurchase.CampusId);
                        MessageApiSetting oldMessageApiSetting = HistoryDetector.CloneObject<MessageApiSetting>(apiSetting);
                        apiSetting.RemainingQty -= messagePurchase.PurchasedMessage;

                        messagePurchase.InstituteId = (long)model.InstituteId;
                        messagePurchase.CampusId = (long)model.CampusId;
                        messagePurchase.PurchasedMessage = model.PurchasedMessage;
                        messagePurchase.Rate = model.Rate;

                        apiSetting.RemainingQty += model.PurchasedMessage;
                        messagePurchase = HistoryDetector.ObjectChangeDetector<MessagePurchase>(oldMessagePurchase, messagePurchase, token, out isChanges, auditLog);
                        if (isChanges)
                        {
                            MessagePurchase result = await messagePurchaseRepository.UpdateAsync(messagePurchase);
                            response.ResponseObj = result;
                            auditLog.Result = "Success";
                            response.Message = "Message Purchase Updated Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                        apiSetting = HistoryDetector.ObjectChangeDetector<MessageApiSetting>(oldMessageApiSetting, apiSetting, token, out bool isSettingChanges);
                        if (isSettingChanges)
                        {
                            await messageApiSettingRepository.UpdateAsync(apiSetting);
                        }
                        transaction.Complete();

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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Message Purchase Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteMessagePurchase(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    MessagePurchase messagePurchase = await messagePurchaseRepository.GetAsync(id);
                    if (messagePurchase != null)
                    {
                        await messagePurchaseRepository.DeleteAsync(messagePurchase);
                        response.Message = "Message Purchase Deleted Successfully";
                        auditLog.Action = "Message Purchase:Delete record with id " + messagePurchase.Id;
                        auditLog.Result = "Success";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = messagePurchase;
                    }
                    else
                    {
                        response.Message = "Not found any Message Purchase";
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
        public async Task<ResponseMessage> SearchMessagePurchaseForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<MessagePurchase> messagePurchases, long count) = await TableDataProvider.GetTableData2<MessagePurchase>(request.Content, token);
                List<MessagePurchaseDetailsViewModel> messagePurchaseDetailsViewModels = new List<MessagePurchaseDetailsViewModel>();

                if (messagePurchases.Count > 0)
                {
                    foreach (MessagePurchase messagePurchase in messagePurchases)
                    {
                        MessagePurchaseDetailsViewModel messagePurchaseDetailsViewModel = new MessagePurchaseDetailsViewModel
                        {
                            Id = messagePurchase.Id,
                            MessagePurchaseNo = messagePurchase.MessagePurchaseNo,
                            Rate = messagePurchase.Rate,
                            PurchasedMessage = messagePurchase.PurchasedMessage,
                            InstituteId = messagePurchase.InstituteId,
                            InstituteName = messagePurchase.InstituteId > 0 ? instituteRepository.Get(messagePurchase.InstituteId).InstituteName : null,
                            CampusName = messagePurchase.CampusId > 0 ? campusRepository.Get(messagePurchase.CampusId).CampusName : null,
                            CampusId = messagePurchase.CampusId,
                            Status = messagePurchase.Status,
                            StatusName = Formater.GetEnumValueDescription<TransferStatus>(messagePurchase.Status),
                            Amount = messagePurchase.PurchasedMessage * messagePurchase.Rate
                        };
                        messagePurchaseDetailsViewModels.Add(messagePurchaseDetailsViewModel);
                    }
                    response.ResponseObj = new { data = messagePurchaseDetailsViewModels, numberOfRow = count };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Message Purchase";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    MessagePurchase messagePurchase = await messagePurchaseRepository.GetAsync(id);

                    if (messagePurchase != null)
                    {
                        MessagePurchaseDetailsViewModel messagePurchaseDetailsViewModel = new MessagePurchaseDetailsViewModel
                        {
                            Id = messagePurchase.Id,
                            InstituteId = messagePurchase.InstituteId,
                            CampusId = messagePurchase.CampusId,
                            MessagePurchaseNo = messagePurchase.MessagePurchaseNo,
                            PurchasedMessage = messagePurchase.PurchasedMessage,
                            Rate = messagePurchase.Rate,
                            Amount = messagePurchase.PurchasedMessage * messagePurchase.Rate,
                            InstituteName = messagePurchase.InstituteId > 0 ? instituteRepository.Get(messagePurchase.InstituteId).InstituteName : null,
                            CampusName = messagePurchase.CampusId > 0 ? campusRepository.Get(messagePurchase.CampusId).CampusName : null,
                            ActionHistory = HistoryDetector.GetHistory(messagePurchase.ActionHistory, userRepository),
                            Status = messagePurchase.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(messagePurchase.Status),
                        };
                        response.ResponseObj = messagePurchaseDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Message Purchase";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<MessageApiSetting> messageApiSettings = await DataController.GetDataList<MessageApiSetting>(token);

                List<Institute> institutes = await instituteRepository.FilterListAsync(x => messageApiSettings.Select(y => y.InstituteId)
                    .Contains(x.Id));
                List<Campus> campuses = await campusRepository.FilterListAsync(x => messageApiSettings.Select(y => y.CampusId)
                    .Contains(x.Id));
                foreach (var setting in messageApiSettings)
                {
                    if (setting.CampusId == 0)
                    {
                        Campus campus = new Campus
                        {
                            Id = 0,
                            InstituteId = setting.InstituteId,
                            CampusName = "For All"
                        };
                        campuses.Add(campus);
                    }
                }
                List<MessagePurchase> messagePurchases = await DataController.GetDataList<MessagePurchase>(token);

                response.ResponseObj = new { lstInstitute = institutes, lstCampuses = campuses, lstMessagePurchase = messagePurchases };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> GetMessagePurchaseHistory(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<MessagePurchase> messagePurchases = await DataController.GetActiveDataListAsync<MessagePurchase>(token);
                decimal totalMessage = 0;
                decimal reamingQty = 0;
                if (messagePurchases.Count > 0)
                {
                    totalMessage = messagePurchases.Sum(x => x.PurchasedMessage);
                    MessageApiSetting messageApiSetting = await DataController
                        .GetCampusDataIfHasElseInstituteData<MessageApiSetting>(x => x.Status == (byte)Status.Active, token);
                    if (messageApiSetting != null)
                        reamingQty = messageApiSetting.RemainingQty;
                }
                response.ResponseObj = new
                {
                    totalMsg = totalMessage,
                    totalUsed = totalMessage - reamingQty,
                    reamingQty = reamingQty
                };
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
