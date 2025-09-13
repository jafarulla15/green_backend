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
    public class FeeCollectionController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly FeeCollectionBLL feeCollectionBLL;
        public FeeCollectionController(TokenExtracter tokenExtracter, FeeCollectionBLL feeCollectionBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.feeCollectionBLL = feeCollectionBLL;
        }

        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> SaveFeeCollection(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    FeeCollectionViewModel feeCollection = JsonConvert.DeserializeObject
                        <FeeCollectionViewModel>(message.Content.ToString());
                    await feeCollectionBLL.SaveFeeCollection(feeCollection, response, token, accessToken);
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
        [Route("addmissionFeeSave")]
        public async Task<ResponseMessage> Save(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    AddmissionFeeCollectionViewModel addmissionFeeCollectionViewModel =
                  JsonConvert.DeserializeObject<AddmissionFeeCollectionViewModel>(requestObject.Content);
                    response = await feeCollectionBLL.SaveAddmissionFee(addmissionFeeCollectionViewModel, response, token, accessToken);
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
        [Route("payApplicationFee")]
        public async Task<ResponseMessage> ApplicationFeeSave(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    FeeCollectionViewModel feeCollectionViewModel =
                  JsonConvert.DeserializeObject<FeeCollectionViewModel>(requestObject.Content);
                    response = await feeCollectionBLL.SaveApplicationFee(feeCollectionViewModel, response, token, accessToken);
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
        [Route("addmissionFeeSearch")]
        public async Task<ResponseMessage> SearchAddmissionFee(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    SearchFeeSettingsViewModel searchFeeSettingsViewModel =
                   JsonConvert.DeserializeObject<SearchFeeSettingsViewModel>(requestObject.Content);
                    response = await feeCollectionBLL.SearchAddmissionFee(searchFeeSettingsViewModel, response, token, accessToken);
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
        public async Task<ResponseMessage> UpdateFeeCollection(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    FeeCollectionViewModel feeCollectionViewModel = JsonConvert.DeserializeObject
                        <FeeCollectionViewModel>(message.Content);
                    response = await feeCollectionBLL.UpdateFeeCollection(feeCollectionViewModel, response, token);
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
        //[Route("search")]
        //public async Task<ResponseMessage> SearchFeeCollection(RequestMessage message)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    try
        //    {
        //        token = await tokenExtracter.ExtractTokenAsync(User);
        //        if (token != null)
        //        {
        //            string sql = JsonConvert.DeserializeObject<string>(message.Content.ToString());
        //            feeCollectionBLL.SearchFeeCollection(sql, response);
        //        }
        //        else
        //            tokenExtracter.UnauthorizedUser(response);               
        //    }
        //    catch (Exception)
        //    {
        //        //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        [HttpPost]
        [Route("searchPayable")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    await feeCollectionBLL.SearchStudentFeePayable(requestObject, response, token, accessToken);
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
        [Route("searchdetails")]
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeCollectionBLL.SearchFeeCollectionDeatils(requestObject, response, token, accessToken);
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
                    response = await feeCollectionBLL.DeleteFeeCollection(requestObject, response, token);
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
                    response = await feeCollectionBLL.searchFeeCollectionForTable(requestObject, response, token, accessToken);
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
        public async Task<ResponseMessage> SearchFeeCollectionAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeCollectionBLL.SearchFeeCollectionAddData(response, token);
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
        [Route("searchDataToPrintFeeCollection")]
        public async Task<ResponseMessage> SearchDataToPrintFeeCollection(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await feeCollectionBLL.SearchDataToPrintFeeCollection(requestObject, response, token, accessToken);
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