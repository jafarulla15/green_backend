using Common.Models;
using CommonBLL;
using Finance.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsLedgerController : ControllerBase
    {
        private readonly TokenExtracter tokenExtracter;
        private readonly StudentLedgerBLL studentLedgerBLL; UserAuthorization token;
        public StudentsLedgerController(TokenExtracter tokenExtracter, StudentLedgerBLL studentLedgerBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.studentLedgerBLL = studentLedgerBLL;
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
                    response.ResponseObj = await studentLedgerBLL.GetStudentLedger(token, requestObject, response, accessToken);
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