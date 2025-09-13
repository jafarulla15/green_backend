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
    public class ExamSettingDetailsController : ControllerBase
    {
        private readonly ExamSettingDetailsBLL examSettingDetailsBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public ExamSettingDetailsController(TokenExtracter tokenExtracter, ExamSettingDetailsBLL examSettingDetailsBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.examSettingDetailsBLL = examSettingDetailsBLL;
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
                    ExamSettingDetailsViewModel examSettingDetailsViewModel =
                    JsonConvert.DeserializeObject<ExamSettingDetailsViewModel>(requestObject.Content);
                    response = await examSettingDetailsBLL.CreateExamSettingDetails
                        (examSettingDetailsViewModel, response, token);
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
                    ExamSettingDetailsViewModel examSettingDetailsViewModel =
                    JsonConvert.DeserializeObject<ExamSettingDetailsViewModel>(requestObject.Content);
                    response = await examSettingDetailsBLL.UpdateExamSettingDetails
                        (examSettingDetailsViewModel, response, token);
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
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await examSettingDetailsBLL.SearchExamSettingDetails(requestObject, response, token);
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