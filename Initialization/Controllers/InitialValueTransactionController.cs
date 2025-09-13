using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Initialization.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Initialization.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InitialValueTransactionController : ControllerBase
    {
        UserAuthorization token;
        private readonly TokenExtracter tokenExtracter;
        private readonly InitialValueTransactionBLL initialValueTransactionBLL;
        public InitialValueTransactionController(TokenExtracter tokenExtracter, InitialValueTransactionBLL initialValueTransactionBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.initialValueTransactionBLL = initialValueTransactionBLL;
        }

        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> SaveFeeCollection(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    var initialValueTransaction = JsonConvert.DeserializeObject<InitialValueTransactionViewModel>
                        (message.Content.ToString());
                    await initialValueTransactionBLL.SaveInitialValueTransaction(initialValueTransaction, response, token, Request, accessToken);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response.StatusCode = (byte)CommonBLL.StatusCode.Failed;
                response.Message = "Processing failed";
            }
            return response;
        }
        [HttpPost]
        [Route("update")]
        public async Task<ResponseMessage> UpdateFeeCollection(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    var model = JsonConvert.DeserializeObject<InitialValueTransactionViewModel>(message.Content);
                    response = await initialValueTransactionBLL.UpdateInitialValueTransaction(model, response, token, Request);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("SearchBySearchKey")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    await initialValueTransactionBLL.SearchPersons(requestObject, response, token, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("tableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await initialValueTransactionBLL.searchInitialValueTransactionForTable(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("addData")]
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await initialValueTransactionBLL.SearchAddData(response, token, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("searchPersonsAmount")]
        public async Task<ResponseMessage> SearchPersonsAmount(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await initialValueTransactionBLL.SearchPersonsAmount(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
