using Common.Models;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceHelper.BLL;
using ServiceHelper.Common;

namespace ServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExceptionLoggerController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly ExceptionLoggerBLL exceptionLoggerBLL;
        public ExceptionLoggerController(TokenExtracter tokenExtracter, ExceptionLoggerBLL exceptionLoggerBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.exceptionLoggerBLL = exceptionLoggerBLL;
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
                    response = await exceptionLoggerBLL.SearchExceptionsForTable(requestObject, response, token);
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
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await exceptionLoggerBLL.SearchDetails(requestObject, response, token);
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