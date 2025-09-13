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
    public class FinanceCommonOperationController : ControllerBase
    {
        UserAuthorization token;
        private readonly TokenExtracter tokenExtracter;
        private readonly CommonOperationBLL commonOperationBLL;
        public FinanceCommonOperationController(TokenExtracter tokenExtracter, CommonOperationBLL commonOperationBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.commonOperationBLL = commonOperationBLL;
        }
        [HttpPost]
        [Route("changeStatus")]
        public async Task<ResponseMessage> Forward(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await commonOperationBLL.ChangeStatus(requestObject, response, token);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                ////response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("studentStatementData")]
        public async Task<ResponseMessage> GetStudentStatementData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await commonOperationBLL.SearchStudentStatementData(response, token);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                ////response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}