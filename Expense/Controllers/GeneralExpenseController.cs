using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Expense.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Expense.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GeneralExpenseController : ControllerBase
    {
        private readonly GeneralExpenseBLL generalExpenseBLL;
        UserAuthorization token;
        private readonly TokenExtracter tokenExtracter;
        public GeneralExpenseController(TokenExtracter tokenExtracter, GeneralExpenseBLL generalExpenseBLL)
        {
            this.generalExpenseBLL = generalExpenseBLL;
            this.tokenExtracter = tokenExtracter;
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
                    GeneralExpenseViewModel generalExpense = JsonConvert.DeserializeObject
                        <GeneralExpenseViewModel>(requestObject.Content);
                    var result = await generalExpenseBLL.CreateGeneralExpense(generalExpense, token, response, Request, accessToken);
                    response.ResponseObj = result.ResponseObj;
                    if (response.ResponseObj != null)
                    {
                        response.Message = "General Expense Save successfully.";
                        response.StatusCode = result.StatusCode;
                    }
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception ex)
            {
                response.StatusCode = (byte)CommonBLL.StatusCode.Exception;
                response.Message = "General Expense save failed";
                string s = ex.ToString();
            }
            return response;
        }
        [HttpPost]
        [Route("update")]
        public async Task<ResponseMessage> update(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    GeneralExpenseViewModel generalExpense = JsonConvert.DeserializeObject
                        <GeneralExpenseViewModel>(requestObject.Content);
                    var result = await generalExpenseBLL.EditGeneralExpense(generalExpense, token, response, Request);
                    response.ResponseObj = result.ResponseObj;
                    if (response.ResponseObj != null)
                    {
                        response.Message = "General Expense Updated successfully.";
                        response.StatusCode = result.StatusCode;
                    }
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception ex)
            {
                response.StatusCode = (int)CommonBLL.StatusCode.Failed;
                response.Message = "General Expense Update failed";
                string s = ex.ToString();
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
                {
                    long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(requestObject.Content));
                    await generalExpenseBLL.SearchGeneralExpense(id, response, token);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception ex)
            {
                response.Message = "Failed to search general expense";
                string s = ex.ToString();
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
                    response = await generalExpenseBLL.DeleteGeneralExpense(requestObject, response, token, Request);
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
        public async Task<ResponseMessage> SearchGeneralExpenseForTable(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    await generalExpenseBLL.SearchGeneralExpenseForTable(response, requestObject, token, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception ex)
            {
                response.Message = "Failed to get general expense data";
                string s = ex.ToString();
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
                    response = await generalExpenseBLL.SearchDetails(requestObject, response, token, Request, accessToken);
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
                    response = await generalExpenseBLL.SearchAddData(requestObject, response, token);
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