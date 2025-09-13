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
    public class EmployeeAllowancePayableController : ControllerBase
    {
        private readonly EmployeeAllowancePayableBLL employeeAllowancePayableBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public EmployeeAllowancePayableController(TokenExtracter tokenExtracter, EmployeeAllowancePayableBLL employeeAllowancePayableBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.employeeAllowancePayableBLL = employeeAllowancePayableBLL;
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
                    var result = await employeeAllowancePayableBLL.CreateEmployeeAllowancePayable(token, accessToken);
                    if (result)
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Success;
                        response.Message = "Employee Allowance Payable generated successfull.";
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
        [Route("searchTableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await employeeAllowancePayableBLL.searchEmployeeAllowancePayableForTable(requestObject, response, token);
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