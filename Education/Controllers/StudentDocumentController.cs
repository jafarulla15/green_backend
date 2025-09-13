using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Education.BLL;
using Education.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentDocumentController : ControllerBase
    {
        private readonly StudentDocumentBLL studentDocumentBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public StudentDocumentController(TokenExtracter tokenExtracter, StudentDocumentBLL studentDocumentBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.studentDocumentBLL = studentDocumentBLL;
        }
        [HttpPost]
        [Route("searchByStudentId")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await studentDocumentBLL.SearchDocumentbyStudentId(response, requestObject, token);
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
        public async Task<ResponseMessage> Update(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    List<StudentDocumentViewModel> studentDocumentViewModels =
                    JsonConvert.DeserializeObject<List<StudentDocumentViewModel>>(requestObject.Content);
                    response = await studentDocumentBLL.UpdateStudentDocumentByStudentId
                        (studentDocumentViewModels, response, token);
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