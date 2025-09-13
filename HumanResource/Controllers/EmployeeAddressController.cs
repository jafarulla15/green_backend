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
    public class EmployeeAddressController : ControllerBase
    {
        private readonly EmployeeAddressBLL employeeAddressBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;

        public EmployeeAddressController(TokenExtracter tokenExtracter, EmployeeAddressBLL employeeAddressBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.employeeAddressBLL = employeeAddressBLL;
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
                    EmployeeAddressViewModel employeeAddressViewModel =
                    JsonConvert.DeserializeObject<EmployeeAddressViewModel>(requestObject.Content);
                    response = await employeeAddressBLL.CreateEmployeeAddress(employeeAddressViewModel, response, token);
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
                    EmployeeAddressViewModel employeeAddressViewModel =
                    JsonConvert.DeserializeObject<EmployeeAddressViewModel>(requestObject.Content);
                    response = await employeeAddressBLL.UpdateEmployeeAddress(employeeAddressViewModel, response, token);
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
        [Route("search")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await employeeAddressBLL.SearchEmployeeAddress(requestObject, response, token);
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
        public async Task<ResponseMessage> searchByEmployeeId(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await employeeAddressBLL.SearchEmployeeAddressByEmployeeId(requestObject, response, token);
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