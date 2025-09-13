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
    public class FeeDeductionController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly FeeDeductionBLL feeDeductionBLL;
        public FeeDeductionController(TokenExtracter tokenExtracter, FeeDeductionBLL feeDeductionBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.feeDeductionBLL = feeDeductionBLL;
        }

        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> SaveFeeDeduction(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    FeeDeductionViewModel feeDeduction = JsonConvert.DeserializeObject
                        <FeeDeductionViewModel>(message.Content.ToString());
                    await feeDeductionBLL.SaveFeeDeduction(feeDeduction, response, token, Request, accessToken);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response.Message = "Processing failed";
            }
            return response;
        }
        [HttpPost]
        [Route("update")]
        public async Task<ResponseMessage> UpdateFeeDeduction(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    FeeDeductionViewModel feeDeductionViewModel = JsonConvert.DeserializeObject
                        <FeeDeductionViewModel>(message.Content);
                    response = await feeDeductionBLL.UpdateFeeDeduction(feeDeductionViewModel, response, token, Request);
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
        //[HttpPost]
        //[Route("searchPayable")]
        //public async Task<ResponseMessage> Search(RequestMessage requestObject)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    try
        //    {
        //        token = await tokenExtracter.ExtractTokenAsync(User);
        //        if (token != null)
        //            await feeDeductionBLL.SearchStudentFeePayable(requestObject, response, token);
        //        else
        //            tokenExtracter.UnauthorizedUser(response);
        //    }
        //    catch (Exception e)
        //    {
        //        //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        [HttpPost]
        [Route("searchdetails")]
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeDeductionBLL.SearchFeeDeductionDeatils(requestObject, response, token, Request, accessToken);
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
                    response = await feeDeductionBLL.DeleteFeeDeduction(requestObject, response, token, Request);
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
                    response = await feeDeductionBLL.searchFeeDeductionForTable(requestObject, response, token, accessToken);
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
        //[Route("feeDeductionAddData")]
        //public async Task<ResponseMessage> SearchFeeDeductionAddData(RequestMessage requestObject)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    try
        //    {
        //        token = await tokenExtracter.ExtractTokenAsync(User);
        //        if (token != null)
        //            response = await feeDeductionBLL.SearchFeeDeductionAddData(response, token);
        //        else
        //            tokenExtracter.UnauthorizedUser(response);
        //    }
        //    catch (Exception e)
        //    {
        //        //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        [HttpPost]
        [Route("searchDataToPrintFeeDeduction")]
        public async Task<ResponseMessage> SearchDataToPrintFeeDeduction(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeDeductionBLL.SearchDataToPrintFeeDeduction(requestObject, response, token, accessToken);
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
