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
    public class ExpenseVoucherController : ControllerBase
    {
        private readonly ExpenseVoucherBLL expenseVoucherBLL;
        UserAuthorization token;
        private readonly TokenExtracter tokenExtracter;
        public ExpenseVoucherController(TokenExtracter tokenExtracter, ExpenseVoucherBLL expenseVoucherBLL)
        {
            this.expenseVoucherBLL = expenseVoucherBLL;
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
                    ExpenseVoucherViewModel generalExpense = JsonConvert.DeserializeObject<ExpenseVoucherViewModel>(requestObject.Content);
                    var result = await expenseVoucherBLL.CreateExpenseVoucher(generalExpense, token, Request, accessToken);
                    if (result.ResponseObj != null && result.StatusCode != (byte)CommonBLL.StatusCode.Exception)
                    {
                        response.Message = "Expense Voucher save successfully.";
                        response.ResponseObj = result.ResponseObj;
                        response.StatusCode = (byte)CommonBLL.StatusCode.Success;
                    }
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Expense Voucher save failed";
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
                    await expenseVoucherBLL.SearchExpenseVoucher(id, response, token);
                    if (response.ResponseObj == null)
                    {
                        response.Message = "Faild to find expense voucher with id: " + id;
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
        [Route("searchForView")]
        public async Task<ResponseMessage> SearchForView(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(requestObject.Content));
                    response = await expenseVoucherBLL.SearchExpenseVoucherForView(id, requestObject, response, token, accessToken);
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
        public async Task<ResponseMessage> update(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();

            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    ExpenseVoucherViewModel expenseVoucher = JsonConvert.DeserializeObject<ExpenseVoucherViewModel>(requestObject.Content);
                    response = await expenseVoucherBLL.UpdateExpenses(expenseVoucher, response, token, Request, accessToken);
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
        [Route("updateWhenAddItem")]
        public async Task<ResponseMessage> updateWhenAddItem(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();

            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    ResponseMessage result = await expenseVoucherBLL.UpdateExpensesWhenAddItem(requestObject, token, accessToken);
                    response = result;
                    if (result.StatusCode == (byte)CommonBLL.StatusCode.Success)
                    {
                        response.Message = "Expense Voucher Submitted successfully";
                        //response.StatusCode = result.StatusCode;
                    }
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed to Update expense voucher";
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
                    response = await expenseVoucherBLL.SearchExpenseVoucherForTable(requestObject, token, response, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed to get expense voucher data";
            }
            return response;
        }
        [HttpPost]
        [Route("expenseVoucherAddData")]
        public async Task<ResponseMessage> SearchFeeCollectionAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await expenseVoucherBLL.SearchExpenseVoucherAddData(response, token);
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
                    response = await expenseVoucherBLL.SearchDetails(requestObject, response, token, Request, accessToken);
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
        public async Task<ResponseMessage> DeleteExpenseVoucher(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await expenseVoucherBLL.DeleteExpenseVoucher(message, response, token, Request);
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