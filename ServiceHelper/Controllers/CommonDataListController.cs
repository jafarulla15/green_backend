using Common.Models;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceHelper.BLL;
using ServiceHelper.Common;

namespace ServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommonDataListController : ControllerBase
    {
        private readonly ServiceHelperCommonDataListBLL commonDataListBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public CommonDataListController(TokenExtracter tokenExtracter, ServiceHelperCommonDataListBLL commonDataListBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.commonDataListBLL = commonDataListBLL;
        }
        [HttpPost]
        [Route("getCommonDataList")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await commonDataListBLL.GetCommonDataList(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}