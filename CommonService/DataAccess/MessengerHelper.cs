using Common.ViewModels;
using CommonService.Functions;
using Newtonsoft.Json;

namespace CommonBLL
{
    public static class MessengerHelper
    {
        public static async Task RequestToSendSMS<TableName>(int actionId, TableName tableObj, IDictionary<string, string> messages, byte modelId, string accessToken) where TableName : class
        {
            SendMobileSMSViewModel<TableName> model = new SendMobileSMSViewModel<TableName>();
            model.ActionId = actionId;
            model.ModelObj = tableObj;
            model.ToWhomAndMessage = messages;
            string data = JsonConvert.SerializeObject(model);
            SendMobileSMSRequestViewModel contentModel = new SendMobileSMSRequestViewModel
            {
                EntityModelId = modelId,
                Data = data
            };
            string content = JsonConvert.SerializeObject(contentModel);
            await ApiHelper.ApiPostAsync<SendMobileSMSViewModel<TableName>>(content, "SendMobileSMS/sendSMS", accessToken);
        }
    }
}
