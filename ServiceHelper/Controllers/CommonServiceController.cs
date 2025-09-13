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
    public class CommonServiceController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly CommonServiceBLL commonServiceBLL;

        public CommonServiceController(TokenExtracter tokenExtracter, CommonServiceBLL commonServiceBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.commonServiceBLL = commonServiceBLL;
        }
        [HttpPost]
        [Route("employeeDetailsData")]
        public async Task<ResponseMessage> EmployeeDetailsData(RequestMessage request)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await commonServiceBLL.SearchEmployeeDetailsData(request, response, token);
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
        [Route("studentDetailsData")]
        public async Task<ResponseMessage> StudentDetailsData(RequestMessage request)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await commonServiceBLL.SearchStudentDetailsData(request, response, token);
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
        [Route("studentStatementData")]
        public async Task<ResponseMessage> StudentStatementData(RequestMessage request)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await commonServiceBLL.SearchStudentStatementData(request, response, token);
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
