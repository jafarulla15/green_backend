using Common.Models;
using CommonBLL;
using Messaging.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Messaging.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SendMobileSMSController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly SendMobileSMSBLL sendMobileSMSBLL;

        public SendMobileSMSController(TokenExtracter tokenExtracter, SendMobileSMSBLL sendMobileSMSBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.sendMobileSMSBLL = sendMobileSMSBLL;
        }
        [HttpPost]
        [Route("sendSMS")]
        public async Task<ResponseMessage> Save(RequestMessage request)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await sendMobileSMSBLL.SendSMS(request, response, token);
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
    }
}
