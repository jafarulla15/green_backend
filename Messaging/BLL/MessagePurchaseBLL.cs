using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Messaging.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace Messaging.BLL
{
    public class MessagePurchaseBLL
    {
        private readonly IRepository<MessagePurchase> messagePurchaseRepository;
        private readonly IRepository<MessageApiSetting> messageApiSettingRepository;
        public MessagePurchaseBLL(IRepository<MessagePurchase> messagePurchaseRepository, IRepository<MessageApiSetting>
            messageApiSettingRepository)
        {
            this.messagePurchaseRepository = messagePurchaseRepository;
            this.messageApiSettingRepository = messageApiSettingRepository;
        }
        public async Task<ResponseMessage> CreateMessagePurchase(MessagePurchaseViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {

                var apiSetting = await messageApiSettingRepository.FilterOneAsync(x => x.InstituteId == model.InstituteId
                    && x.CampusId == model.CampusId);
                if (apiSetting != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<MessagePurchase>
                        (await messagePurchaseRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Message Purchase! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateMessagePurchase(MessagePurchaseViewModel model,
            ResponseMessage response, UserAuthorization token)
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
                        messagePurchase = HistoryDetector.ObjectChangeDetector<MessagePurchase>(oldMessagePurchase, messagePurchase, token, out isChanges);
                        if (isChanges)
                        {
                            MessagePurchase result = await messagePurchaseRepository.UpdateAsync(messagePurchase);
                            response.ResponseObj = result;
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Message Purchase Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteMessagePurchase(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    MessagePurchase messagePurchase = await messagePurchaseRepository.GetAsync(id);
                    if (messagePurchase != null)
                    {
                        await messagePurchaseRepository.DeleteAsync(messagePurchase);
                        response.Message = "Message Purchase Deleted Successfully";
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchMessagePurchaseForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<MessagePurchase> messagePurchases, long count) = await TableDataProvider.GetTableData2<MessagePurchase>(request.Content, token);
                List<MessagePurchaseDetailsViewModel> messagePurchaseDetailsViewModels = new List<MessagePurchaseDetailsViewModel>();

                if (messagePurchases.Count > 0)
                {
                    List<CampusesDetailsViewModel> campuses = await ApiHelper.ApiPostAsync<List<CampusesDetailsViewModel>>("0", "Campuses/search", accessToken);

                    foreach (MessagePurchase messagePurchase in messagePurchases)
                    {
                        MessagePurchaseDetailsViewModel messagePurchaseDetailsViewModel = new MessagePurchaseDetailsViewModel
                        {
                            Id = messagePurchase.Id,
                            MessagePurchaseNo = messagePurchase.MessagePurchaseNo,
                            Rate = messagePurchase.Rate,
                            PurchasedMessage = messagePurchase.PurchasedMessage,
                            InstituteId = messagePurchase.InstituteId,
                            CampusId = messagePurchase.CampusId,
                            Status = messagePurchase.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(messagePurchase.Status),
                            Amount = messagePurchase.PurchasedMessage * messagePurchase.Rate,
                            InstituteName = campuses.Count > 0 ? campuses.Find(x => x.Id == messagePurchase.InstituteId).InstituteName : null,
                            CampusName = messagePurchase.CampusId > 0 ? campuses.Find(x => x.Id == messagePurchase.CampusId).CampusName : null
                        };
                        messagePurchaseDetailsViewModels.Add(messagePurchaseDetailsViewModel);
                    }
                    response.ResponseObj = new
                    {
                        data = messagePurchaseDetailsViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, MessagePurchase>(request.Content, "Status", token)
                    };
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
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    MessagePurchase messagePurchase = await messagePurchaseRepository.GetAsync(id);

                    if (messagePurchase != null)
                    {
                        List<CampusesDetailsViewModel> campuses = await ApiHelper.ApiPostAsync<List<CampusesDetailsViewModel>>("0", "Campuses/search", accessToken);
                        MessagePurchaseDetailsViewModel messagePurchaseDetailsViewModel = new MessagePurchaseDetailsViewModel
                        {
                            Id = messagePurchase.Id,
                            InstituteId = messagePurchase.InstituteId,
                            CampusId = messagePurchase.CampusId,
                            MessagePurchaseNo = messagePurchase.MessagePurchaseNo,
                            PurchasedMessage = messagePurchase.PurchasedMessage,
                            Rate = messagePurchase.Rate,
                            Amount = messagePurchase.PurchasedMessage * messagePurchase.Rate,
                            ActionHistory = await HistoryDetector.GetHistory(messagePurchase.ActionHistory, accessToken),
                            Status = messagePurchase.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(messagePurchase.Status),
                            InstituteName = messagePurchase.InstituteId > 0 ? campuses.Find(x => x.Id == messagePurchase.InstituteId).InstituteName : null,
                            CampusName = messagePurchase.CampusId > 0 ? campuses.Find(x => x.Id == messagePurchase.CampusId).CampusName : null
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
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                List<MessageApiSetting> messageApiSettings = await DataController.GetDataList<MessageApiSetting>(token);

                string content = JsonConvert.SerializeObject((byte)CommonData.lstCampuses + "," + (byte)CommonData.lstInstitute);
                CommonDataListViewModel commonDataList = await ApiHelper.ApiPostAsync<CommonDataListViewModel>(content, "CommonDataList/getCommonDataList", accessToken);

                List<Institute> institutes = commonDataList.lstInstitute.FindAll(x => messageApiSettings.Select(y => y.InstituteId)
                    .Contains(x.Id));
                List<Campus> campuses = commonDataList.lstCampuses.FindAll(x => messageApiSettings.Select(y => y.CampusId)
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
