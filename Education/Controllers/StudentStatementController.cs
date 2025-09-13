using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Education.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentStatementController : ControllerBase
    {
        private readonly TokenExtracter tokenExtracter;
        private readonly StudentStatementBLL studentStatementBLL;
        UserAuthorization token;
        public StudentStatementController(TokenExtracter tokenExtracter, StudentStatementBLL studentStatementBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.studentStatementBLL = studentStatementBLL;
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
                    StudentStateMentSearchViewModel model = JsonConvert
                    .DeserializeObject<StudentStateMentSearchViewModel>(requestObject.Content);
                    response = await studentStatementBLL.GetStudentStatement(model, response, token, accessToken);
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
    }
}