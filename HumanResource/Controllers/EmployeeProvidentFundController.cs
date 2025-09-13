using Common.Models;
using CommonBLL;
using HumanResource.BLL;
using HumanResource.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumanResource.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeProvidentFundController : ControllerBase
    {
        private readonly EmployeeProvidentFundBLL employeeProvidentFundBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public EmployeeProvidentFundController(TokenExtracter tokenExtracter, EmployeeProvidentFundBLL employeeProvidentFundBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.employeeProvidentFundBLL = employeeProvidentFundBLL;
        }
        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> Save(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    var result = await employeeProvidentFundBLL.CreateEmployeeProvidentFund(token, accessToken);
                    if (result)
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Success;
                        response.Message = "Employee Provident Fund generated successfully.";
                    }
                    else
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Failed;
                        response.Message = "Something going wrong! Please try again...";
                    }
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
                    response = await employeeProvidentFundBLL.SearchEmployeeProvidentFundForTable(requestObject, response, token);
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
        [Route("searchDetails")]
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await employeeProvidentFundBLL.SearchDetails(requestObject, response, token, accessToken);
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