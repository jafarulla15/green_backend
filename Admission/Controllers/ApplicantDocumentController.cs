using Admission.BLL;
using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admission.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ApplicantDocumentController : ControllerBase
    {
        private UserAuthorization token;
        private readonly TokenExtracter tokenExtracter;
        private readonly ApplicantDocumentBLL applicantDocumentBLL;
        public ApplicantDocumentController(TokenExtracter tokenExtracter, ApplicantDocumentBLL applicantDocumentBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.applicantDocumentBLL = applicantDocumentBLL;
        }
        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> SaveApplicantsDocuments([FromBody] RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    List<ApplicantDocumentViewModel> doc = JsonConvert.DeserializeObject<List<ApplicantDocumentViewModel>>(message.Content);
                    var result = await applicantDocumentBLL.SaveDocument(doc, token);
                    if (result.Count > 0)
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Success;
                        response.Message = "Upload successfull";
                    }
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
        [Route("search")]
        public async Task<ResponseMessage> SearchDocument(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    long applicantID = JsonConvert.DeserializeObject<long>(message.Content);
                    var lst = await applicantDocumentBLL.FilterDocumentByApplicantID(applicantID);
                    response.ResponseObj = lst;
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception ex)
            {
                //response = await ExceptionLogger.LogExceptionAsync(ex, token, response);
            }
            return response;
        }

    }
}
