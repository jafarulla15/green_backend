//using Common.Models;
//using Common.ViewModels;
//using CommonBLL;
//using Examination.BLL;
//using Examination.Common;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;

//namespace Examination.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [Authorize]
//    public class ExaminerDetailsController : ControllerBase
//    {
//        private readonly ExaminerDetailsBLL examinerDetailsBLL;
//        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
//        public ExaminerDetailsController(TokenExtracter tokenExtracter, ExaminerDetailsBLL examinerDetailsBLL)
//        {
//            this.tokenExtracter = tokenExtracter;
//            this.examinerDetailsBLL = examinerDetailsBLL;
//        }
//        [HttpPost]
//        [Route("save")]
//        public async Task<ResponseMessage> Save(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                {
//                    ExaminerDetailsViewModel examinerDetailsViewModel = JsonConvert.DeserializeObject<ExaminerDetailsViewModel>(requestObject.Content);
//                    response = await examinerDetailsBLL.CreateExaminerDetails(examinerDetailsViewModel, response, token);
//                }
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        [HttpPost]
//        [Route("update")]
//        public async Task<ResponseMessage> Update(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                {
//                    ExaminerDetailsViewModel examinerDetailsViewModel = JsonConvert.DeserializeObject<ExaminerDetailsViewModel>(requestObject.Content);
//                    response = await examinerDetailsBLL.UpdateExaminerDetails(examinerDetailsViewModel, response, token);
//                }
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        [HttpPost]
//        [Route("delete")]
//        public async Task<ResponseMessage> Delete(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                    response = await examinerDetailsBLL.DeleteExaminerDetails(requestObject, response, token);
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        [HttpPost]
//        [Route("search")]
//        public async Task<ResponseMessage> Search(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                    response = await examinerDetailsBLL.SearchExaminerDetails(requestObject, response, token);
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        [HttpPost]
//        [Route("searchTableData")]
//        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                    response = await examinerDetailsBLL.searchExaminerDetailsForTable(response, token);
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        [HttpPost]
//        [Route("searchDetails")]
//        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
//        {
//            ResponseMessage response = new ResponseMessage();
//            try
//            {
//                var accessToken = await HttpContext.GetTokenAsync("access_token");
//                token = await tokenExtracter.ExtractTokenAsync(accessToken);
//                if (token != null)
//                    response = await examinerDetailsBLL.SearchDetails(requestObject, response, token);
//                else
//                    tokenExtracter.UnauthorizedUser(response);
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//    }
//}