using CommonBLL;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace GreenLeafServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagePurchaseController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly MessagePurchaseBLL messagePurchaseBLL;

        public MessagePurchaseController(TokenExtracter tokenExtracter, MessagePurchaseBLL messagePurchaseBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.messagePurchaseBLL = messagePurchaseBLL;
        }
        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> Save(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    MessagePurchaseViewModel messagePurchaseViewModel =
                    JsonConvert.DeserializeObject<MessagePurchaseViewModel>(requestObject.Content);
                    response = await messagePurchaseBLL.CreateMessagePurchase(messagePurchaseViewModel, response, token, Request);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("update")]
        public async Task<ResponseMessage> Update(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    MessagePurchaseViewModel messagePurchaseViewModel =
                    JsonConvert.DeserializeObject<MessagePurchaseViewModel>(requestObject.Content);
                    response = await messagePurchaseBLL.UpdateMessagePurchase(messagePurchaseViewModel, response, token, Request);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("delete")]
        public async Task<ResponseMessage> Delete(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messagePurchaseBLL.DeleteMessagePurchase(requestObject, response, token, Request);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //[HttpPost]
        //[Route("search")]
        //public async Task<ResponseMessage> Search(RequestMessage requestObject)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    try
        //    {
        //        token = await tokenExtracter.ExtractTokenAsync(User);
        //        if (token != null)
        //            response = await messagePurchaseBLL.SearchAcademicYear(requestObject, response, token);
        //        else
        //            tokenExtracter.UnauthorizedUser(response);                
        //    }
        //    catch (Exception e)
        //    {
        //        response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        [HttpPost]
        [Route("tableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messagePurchaseBLL.SearchMessagePurchaseForTable(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("searchDetails")]
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messagePurchaseBLL.SearchDetails(requestObject, response, token, Request);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("addData")]
        public async Task<ResponseMessage> SearchAcademicYearAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messagePurchaseBLL.SearchAddData(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("messagePurchaseHistory")]
        public async Task<ResponseMessage> SearchMessagePurchaseHistory(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messagePurchaseBLL.GetMessagePurchaseHistory(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}