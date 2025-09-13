using Common.EntityModels;
using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Messaging.Common;
using Newtonsoft.Json;

namespace Messaging.BLL
{
    public class SendMobileSMSBLL
    {
        public async Task<ResponseMessage> SendSMS(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                SendMobileSMSRequestViewModel model = JsonConvert.DeserializeObject<SendMobileSMSRequestViewModel>(request.Content);
                switch (model.EntityModelId)
                {
                    case (byte)MessageSendTo.Student:
                        {
                            SendMobileSMSViewModel<Student> messageObj = JsonConvert.DeserializeObject<SendMobileSMSViewModel<Student>>(model.Data);
                            await Messenger.SendMobileMessage<Student>(messageObj.ActionId, token, messageObj.ToWhomAndMessage, messageObj.ModelObj);
                        }
                        break;
                    case (byte)MessageSendTo.Employee:
                        {
                            SendMobileSMSViewModel<Employee> messageObj = JsonConvert.DeserializeObject<SendMobileSMSViewModel<Employee>>(model.Data);
                            await Messenger.SendMobileMessage<Employee>(messageObj.ActionId, token, messageObj.ToWhomAndMessage, messageObj.ModelObj);
                        }
                        break;
                    case (byte)MessageSendTo.ExternalDiningBoarder:
                        {
                            SendMobileSMSViewModel<NonEmployee> messageObj = JsonConvert.DeserializeObject<SendMobileSMSViewModel<NonEmployee>>(model.Data);
                            await Messenger.SendMobileMessage<NonEmployee>(messageObj.ActionId, token, messageObj.ToWhomAndMessage, messageObj.ModelObj);
                        }
                        break;
                    default:
                        {
                            response.StatusCode = (byte)StatusCode.NotFound;
                            response.Message = "Not found any Message Purchase";
                        }
                        break;
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
