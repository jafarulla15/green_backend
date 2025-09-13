using CommonBLL;
using GreenLeafServiceHelper.Models;
using Microsoft.AspNetCore.Mvc;

namespace GreenLeafServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConmmonDataListController : ControllerBase
    {
        private readonly CommonDataListBLL commonDataListBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public ConmmonDataListController(TokenExtracter tokenExtracter, CommonDataListBLL commonDataListBLL)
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
                token = await tokenExtracter.ExtractTokenAsync(User);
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