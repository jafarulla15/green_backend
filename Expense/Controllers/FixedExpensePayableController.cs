using Common.Models;
using CommonBLL;
using Expense.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Expense.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FixedExpensePayableController : ControllerBase
    {
        private readonly FixedExpensePayableBLL fixedExpensePayableBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public FixedExpensePayableController(TokenExtracter tokenExtracter, FixedExpensePayableBLL fixedExpensePayableBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.fixedExpensePayableBLL = fixedExpensePayableBLL;
        }
        [HttpPost]
        [Route("search")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await fixedExpensePayableBLL.SearchFixedExpensePayable(requestObject, response, token, accessToken);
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
        [Route("searchTableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await fixedExpensePayableBLL.SearchFixedExpensePayableForTable(requestObject, response, token, accessToken);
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