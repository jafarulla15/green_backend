using Common.Models;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.BLL;

namespace Reporting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CashBookController : ControllerBase
    {
        private readonly CashBookBLL cashBookBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public CashBookController(TokenExtracter tokenExtracter, CashBookBLL cashBookBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.cashBookBLL = cashBookBLL;
        }
        [HttpPost]
        [Route("search")]
        public async Task<ResponseMessage> GetCashBook(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await cashBookBLL.GetCashBook(requestObject, response, token, accessToken);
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