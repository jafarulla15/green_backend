using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Fee.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Fee.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeeAdditionController : ControllerBase
    {
        private readonly FeeAdditionBLL feeAdditionBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public FeeAdditionController(TokenExtracter tokenExtracter, FeeAdditionBLL feeAdditionBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.feeAdditionBLL = feeAdditionBLL;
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
                    FeeAdditionViewModel fee = JsonConvert.DeserializeObject<FeeAdditionViewModel>(requestObject.Content);
                    response = await feeAdditionBLL.SaveFeeAdditon(fee, response, token, accessToken);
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
        [Route("Update")]
        public async Task<ResponseMessage> Update(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    FeePayableViewModel fee = JsonConvert.DeserializeObject<FeePayableViewModel>(requestObject.Content);
                    response = await feeAdditionBLL.UpdateFeeAddition(fee, response, token);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response.Message = "Something going wrong! Please try again...";
                response.StatusCode = (byte)CommonBLL.StatusCode.Exception;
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
                    response = await feeAdditionBLL.searchFeeAdditionForTable(requestObject, response, token);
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
        [Route("cancel")]
        public async Task<ResponseMessage> CancelFeeAddition(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeAdditionBLL.CancelFeeAddition(requestObject, response, token);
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
        [Route("details")]
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeAdditionBLL.SearchDetails(requestObject, response, token, accessToken);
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
        [Route("feeCollectionAddData")]
        public async Task<ResponseMessage> SearchFeeAdditionAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeAdditionBLL.SearchFeeAdditionAddData(requestObject, response, token, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                // //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}