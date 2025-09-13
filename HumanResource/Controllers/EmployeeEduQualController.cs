using Common.Models;
using Common.ViewModels;
using CommonBLL;
using HumanResource.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HumanResource.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeEduQualController : ControllerBase
    {
        private readonly EmployeeEduQualBLL employeeEduQualBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public EmployeeEduQualController(TokenExtracter tokenExtracter, EmployeeEduQualBLL employeeEduQualBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.employeeEduQualBLL = employeeEduQualBLL;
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
                    List<EmployeeEduQualViewModel> employeesViewModels =
                   JsonConvert.DeserializeObject<List<EmployeeEduQualViewModel>>(requestObject.Content);
                    response = await employeeEduQualBLL.CreateEmployeeEduQual(employeesViewModels, response, token);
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
        [Route("searchByEmployeeId")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await employeeEduQualBLL.SearchEmployeeEduQualByEmployeeId(requestObject, response, token);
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
        [Route("update")]
        public async Task<ResponseMessage> Update(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    List<EmployeeEduQualViewModel> employeesViewModels =
                    JsonConvert.DeserializeObject<List<EmployeeEduQualViewModel>>(requestObject.Content);
                    response = await employeeEduQualBLL.UpdateEmployeeEduQuaByEmployeeId(employeesViewModels, response, token);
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