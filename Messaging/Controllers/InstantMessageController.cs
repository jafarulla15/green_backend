using Common.Models;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Messaging.Common;
using Messaging.BLL;

namespace Messaging.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InstantMessageController : ControllerBase
    {
        private readonly InstantMessageBLL instantMessageBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public InstantMessageController(TokenExtracter tokenExtracter, InstantMessageBLL instantMessageBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.instantMessageBLL = instantMessageBLL;
        }
        [HttpPost]
        [Route("addData")]
        public async Task<ResponseMessage> AddData(RequestMessage request)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await instantMessageBLL.InstantMessageAddData(request, token, response, accessToken);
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
        [Route("sendMessage")]
        public async Task<ResponseMessage> MessageSend(RequestMessage request)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await instantMessageBLL.SendMessageByNumber(request, response, token);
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
    }
}