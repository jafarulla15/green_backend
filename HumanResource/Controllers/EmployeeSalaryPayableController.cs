using Common.Models;
using CommonBLL;
using HumanResource.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HumanResource.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeSalaryPayableController : ControllerBase
    {
        private readonly EmployeeSalaryPayableBLL employeeSalaryPayableBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public EmployeeSalaryPayableController(TokenExtracter tokenExtracter, EmployeeSalaryPayableBLL employeeSalaryPayableBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.employeeSalaryPayableBLL = employeeSalaryPayableBLL;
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
                    response = await employeeSalaryPayableBLL.CreateEmployeeSalaryPayable(token, response, accessToken).ConfigureAwait(false);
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
                    response = await employeeSalaryPayableBLL.searchEmployeeSalaryPayableForTable(requestObject, response, token);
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