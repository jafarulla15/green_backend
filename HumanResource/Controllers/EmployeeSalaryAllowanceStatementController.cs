using Common.Models;
using Common.ViewModels;
using CommonBLL;
using HumanResource.BLL;
using HumanResource.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HumanResource.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeSalaryAllowanceStatementController : ControllerBase
    {
        private readonly EmployeeSalaryAllowanceStatementBLL salaryAllowanceStatementBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public EmployeeSalaryAllowanceStatementController(TokenExtracter tokenExtracter,
            EmployeeSalaryAllowanceStatementBLL salaryAllowanceStatementBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.salaryAllowanceStatementBLL = salaryAllowanceStatementBLL;
        }
        [HttpPost]
        [Route("statement")]
        public async Task<ResponseMessage> SearchDiningBoarderStatement(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    EmployeeSalaryAllowanceStatementSearchVM searchVM = JsonConvert.DeserializeObject
                        <EmployeeSalaryAllowanceStatementSearchVM>(requestObject.Content);
                    response = await salaryAllowanceStatementBLL
                        .GetEmployeeSalaryStatement(searchVM, response, token, accessToken);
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
    }
}