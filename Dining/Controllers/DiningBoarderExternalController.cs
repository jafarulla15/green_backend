//using Common.Models;
//using Common.ViewModels;
//using CommonBLL;
//using Dining.BLL;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;

//namespace Dining.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]
//    public class DiningBoarderExternalController : ControllerBase
//    {
//        private readonly DiningBoarderExternalBLL diningBorderExternalBLL;
//        UserAuthorization token;
//        private readonly TokenExtracter tokenExtracter;
//        public DiningBoarderExternalController(TokenExtracter tokenExtracter, DiningBoarderExternalBLL diningBorderExternalBLL)
//        {
//            this.tokenExtracter = tokenExtracter;
//            this.diningBorderExternalBLL = diningBorderExternalBLL;
//        }
//        [HttpPost]
//        [Route("save")]
//        public async Task<ResponseMessage> Save(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                {
//                    DiningBorderExternalViewModel diningBorderExternalViewModel =
//                    JsonConvert.DeserializeObject<DiningBorderExternalViewModel>(requestObject.Content);
//                    response = await diningBorderExternalBLL.CreateDiningBorderExternal
//                        (diningBorderExternalViewModel, response, token, accessToken);
//                }
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        [HttpPost]
//        [Route("update")]
//        public async Task<ResponseMessage> Update(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                {
//                    DiningBorderExternalViewModel diningBorderExternalViewModel =
//                  JsonConvert.DeserializeObject<DiningBorderExternalViewModel>(requestObject.Content);
//                    response = await diningBorderExternalBLL.UpdateDiningBorderExternal(diningBorderExternalViewModel, response, token);
//                }
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        [HttpPost]
//        [Route("search")]
//        public async Task<ResponseMessage> Search(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                    response = await diningBorderExternalBLL.SearchDiningBorderExternal(requestObject, response, token);
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//    }
//}