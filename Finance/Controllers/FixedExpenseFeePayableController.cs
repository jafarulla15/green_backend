using Common.Models;
using CommonBLL;
using Finance.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FixedExpenseFeePayableController : ControllerBase
    {
        private readonly FixedExpensePayableBLL fixedExpensePayable;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public FixedExpenseFeePayableController(TokenExtracter tokenExtracter, FixedExpensePayableBLL fixedExpensePayable)
        {
            this.tokenExtracter = tokenExtracter;
            this.fixedExpensePayable = fixedExpensePayable;
        }
        [HttpPost]
        [Route("create")]
        public async Task<ResponseMessage> Create(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response.ResponseObj = await fixedExpensePayable.CreateFeePayable(response, token, accessToken);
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