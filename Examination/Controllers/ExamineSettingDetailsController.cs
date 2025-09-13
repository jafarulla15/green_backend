using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Examination.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Examination.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExamineSettingDetailsController : ControllerBase
    {
        private readonly ExamineSettingDetailsBLL examineSettingDetailsBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public ExamineSettingDetailsController(TokenExtracter tokenExtracter, ExamineSettingDetailsBLL examineSettingDetailsBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.examineSettingDetailsBLL = examineSettingDetailsBLL;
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
                    List<ExamineSettingDetailsViewModel> examineSettingDetailsViewModel =
                    JsonConvert.DeserializeObject<List<ExamineSettingDetailsViewModel>>(requestObject.Content);
                    response = await examineSettingDetailsBLL.CreateExamineSettingDetails
                        (examineSettingDetailsViewModel, response, token);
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
                    ExamineSettingDetailsViewModel examSettingDetailsViewModel =
                    JsonConvert.DeserializeObject<ExamineSettingDetailsViewModel>(requestObject.Content);
                    response = await examineSettingDetailsBLL.UpdateExamineSettingDetails(examSettingDetailsViewModel, response, token);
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
                    response = await examineSettingDetailsBLL.SearchExamSettingDetails(requestObject, response, token);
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
        public async Task<ResponseMessage> AddData(RequestMessage requestObject)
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
                    response = await examineSettingDetailsBLL.SearchAddData(requestObject, response, token, accessToken);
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