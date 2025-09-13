using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Examination.BLL;
using Examination.Common;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Examination.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExamObtainedMarkDetailsController : ControllerBase
    {
        private readonly ExamObtainedMarkDetailsBLL examObtainedMarkDetailsBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public ExamObtainedMarkDetailsController(TokenExtracter tokenExtracter, ExamObtainedMarkDetailsBLL examObtainedMarkDetailsBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.examObtainedMarkDetailsBLL = examObtainedMarkDetailsBLL;
        }
        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> Save(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    List<ExamObtainedMarkDetailsAddDataViewModel> examObtainedMarkDetailsViewModel =
                   JsonConvert.DeserializeObject<List<ExamObtainedMarkDetailsAddDataViewModel>>(requestObject.Content);
                    response = await examObtainedMarkDetailsBLL.CreateExamObtainedMarkDetails(examObtainedMarkDetailsViewModel, response, token);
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
        [Route("searchExamObtainedMarkSubjectWise")]
        public async Task<ResponseMessage> SearchExamObtainedMarkSubjectWise(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await examObtainedMarkDetailsBLL.SearchExamObtainedMarkSubjectWise(requestObject, response, token, accessToken);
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
        [Route("addData")]
        public async Task<ResponseMessage> SearchExamineSettingPublish(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await examObtainedMarkDetailsBLL.SearchAddData(requestObject, response, token, accessToken);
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