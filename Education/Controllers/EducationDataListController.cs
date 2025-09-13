using Common.Models;
using CommonBLL;
using Education.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EducationDataListController : ControllerBase
    {
        private readonly EducationDataListBLL dataListBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public EducationDataListController(TokenExtracter tokenExtracter, EducationDataListBLL dataListBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.dataListBLL = dataListBLL;
        }
        [HttpPost]
        [Route("getDataList")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await dataListBLL.GetCommonDataList(requestObject, response, token);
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