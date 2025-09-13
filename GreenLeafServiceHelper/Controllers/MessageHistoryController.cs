using CommonBLL;
using GreenLeafServiceHelper.Models;
using Microsoft.AspNetCore.Mvc;

namespace GreenLeafServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageHistoryController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly MessageHistoryBLL messageHistoryBLL;

        public MessageHistoryController(TokenExtracter tokenExtracter, MessageHistoryBLL messageHistoryBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.messageHistoryBLL = messageHistoryBLL;
        }
        [HttpPost]
        [Route("tableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messageHistoryBLL.SearchMessageHistoryForTable(requestObject, response, token);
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