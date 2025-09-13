using BalanceTransfer.BLL;
using Common.Models;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BalanceTransfer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BalanceCheckerController : ControllerBase
    {
        UserAuthorization token;
        private readonly BalanceCheckerBLL balanceChecker;
        private readonly TokenExtracter tokenExtracter;

        public BalanceCheckerController(BalanceCheckerBLL balanceChecker, TokenExtracter tokenExtracter)
        {
            this.balanceChecker = balanceChecker;
            this.tokenExtracter = tokenExtracter;
        }
        [HttpPost]
        [Route("check")]
        public async Task<ResponseMessage> CheckBalance(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    var setting = new { paymentModeId = 0, checkerId = 0 };
                    dynamic selializeData = JsonConvert.DeserializeObject(requestObject.Content, setting.GetType());
                    response.ResponseObj = new { amount = await balanceChecker.CheckBalance((byte)selializeData.paymentModeId, (long)selializeData.checkerId, token, accessToken) };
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