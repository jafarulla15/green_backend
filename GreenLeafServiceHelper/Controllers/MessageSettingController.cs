using CommonBLL;
using GreenLeafServiceHelper.Models;
using Microsoft.AspNetCore.Mvc;

namespace GreenLeafServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageSettingController : ControllerBase
    {
        private readonly MessageSettingBLL messageSettingBLL;
        UserAuthorization token;
        private readonly TokenExtracter tokenExtracter;

        public MessageSettingController(TokenExtracter tokenExtracter, MessageSettingBLL messageSettingBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.messageSettingBLL = messageSettingBLL;
        }
        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> Save(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messageSettingBLL.SaveMessageSetting(requestObject, response, token, Request);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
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
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messageSettingBLL.UpdateMessageSetting(requestObject, response, token, Request);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("delete")]
        public async Task<ResponseMessage> Delete(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messageSettingBLL.DeleteMessageSetting(requestObject, response, token, Request);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //[HttpPost]
        //[Route("search")]
        //public async Task<ResponseMessage> Search(RequestMessage requestObject)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    try
        //    {
        //        token = await tokenExtracter.ExtractTokenAsync(User);
        //        if (token != null)
        //            response = await academicYearBLL.SearchAcademicYear(requestObject, response, token);
        //        else
        //            tokenExtracter.UnauthorizedUser(response);               
        //    }
        //    catch (Exception e)
        //    {
        //        response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        [HttpPost]
        [Route("tableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messageSettingBLL.SearchMessageSettingForTable(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        //[HttpPost]
        //[Route("searchDetails")]
        //public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    try
        //    {
        //        token = await tokenExtracter.ExtractTokenAsync(User);
        //        if (token != null)
        //            response = await academicYearBLL.SearchDetails(requestObject, response, token);
        //        else
        //            tokenExtracter.UnauthorizedUser(response);               
        //    }
        //    catch (Exception e)
        //    {
        //        response = await ExceptionLogger.LogExceptionAsync(e, token, response);
        //    }
        //    return response;
        //}
        [HttpPost]
        [Route("addData")]
        public async Task<ResponseMessage> SearchAcademicYearAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await messageSettingBLL.SearchAddData(requestObject, response, token);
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