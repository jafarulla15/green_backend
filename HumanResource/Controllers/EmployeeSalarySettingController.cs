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
    public class EmployeeSalarySettingController : ControllerBase
    {
        private readonly EmployeeSalarySettingBLL employeeSalarySettingBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public EmployeeSalarySettingController(TokenExtracter tokenExtracter, EmployeeSalarySettingBLL employeeSalarySettingBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.employeeSalarySettingBLL = employeeSalarySettingBLL;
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
                    EmployeeSalarySettingViewModel employeeSalarySettingViewModel =
                    JsonConvert.DeserializeObject<EmployeeSalarySettingViewModel>(requestObject.Content);
                    response = await employeeSalarySettingBLL.CreateEmployeeSalarySetting
                        (employeeSalarySettingViewModel, response, token, accessToken);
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
                    EmployeeSalarySettingViewModel employeeSalarySettingViewModel =
                  JsonConvert.DeserializeObject<EmployeeSalarySettingViewModel>(requestObject.Content);
                    response = await employeeSalarySettingBLL.UpdateEmployeeSalarySetting
                        (employeeSalarySettingViewModel, response, token);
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
        [Route("delete")]
        public async Task<ResponseMessage> Delete(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await employeeSalarySettingBLL.DeleteEmployeeSalarySetting(requestObject, response, token);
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
                    response = await employeeSalarySettingBLL.SearchEmployeeSalarySetting(requestObject, response, token);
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
                    response = await employeeSalarySettingBLL.SearchEmployeeSalarySettingForTable(requestObject, response, token);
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
                    response = await employeeSalarySettingBLL.SearchDetails(requestObject, response, token, accessToken);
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
        [Route("incrementDecrement")]
        public async Task<ResponseMessage> IncrementOrDecrement(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    EmployeeSalarySettingViewModel employeeSalarySettingViewModel =
                                         JsonConvert.DeserializeObject<EmployeeSalarySettingViewModel>(requestObject.Content);
                    response = await employeeSalarySettingBLL.IncrementOrDecrementEmployee(employeeSalarySettingViewModel, response, token, accessToken);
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
        [Route("addData")]
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await employeeSalarySettingBLL.SearchAddData(requestObject, response, token, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //[HttpPost]
        //[Route("getSalaryDetails")]
        //public async Task<ResponseMessage> SearchSalaryDetails(RequestMessage requestObject)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    try
        //    {
        //        var accessToken = await HttpContext.GetTokenAsync("access_token");
        //        token = await tokenExtracter.ExtractTokenAsyn(User, accessToken);
        //        if (token != null)
        //            response = await employeeSalarySettingBLL.GetEmployeeSalarySettingDetails(requestObject, response);
        //        else
        //            tokenExtracter.UnauthorizedUser(response);
        //    }
        //    catch (Exception e)
        //    {
        //        response.StatusCode = (byte)CommonBLL.StatusCode.Exception;
        //        response.Message = "Something going wrong! Please try again...";
        //    }
        //    return response;
        //}
    }
}