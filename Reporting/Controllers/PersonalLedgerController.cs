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
    public class PersonalLedgerController : ControllerBase
    {
        private readonly PersonalLedgerBLL personalLedgerBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public PersonalLedgerController(TokenExtracter tokenExtracter, PersonalLedgerBLL personalLedgerBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.personalLedgerBLL = personalLedgerBLL;
        }
        [HttpPost]
        [Route("search")]
        public async Task<ResponseMessage> GetJournalData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await personalLedgerBLL.GetPersonalLedger(requestObject, response, token, accessToken);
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