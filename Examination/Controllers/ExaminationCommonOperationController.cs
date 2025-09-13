using Common.Models;
using CommonBLL;
using Examination.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExaminationCommonOperationController : ControllerBase
    {
        UserAuthorization token;
        private readonly TokenExtracter tokenExtracter;
        private readonly CommonOperationBLL commonOperationBLL;
        public ExaminationCommonOperationController(TokenExtracter tokenExtracter, CommonOperationBLL commonOperationBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.commonOperationBLL = commonOperationBLL;
        }
        [HttpPost]
        [Route("changeStatus")]
        public async Task<ResponseMessage> Forward(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await commonOperationBLL.ChangeStatus(requestObject, response, token);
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
        [Route("forwardet")]
        public async Task<ResponseMessage> DatabaseBackUp(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {

                }
                else
                    tokenExtracter.UnauthorizedUser(response);
                response = await commonOperationBLL.ChangeStatus(requestObject, response, token);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("populateDatabase")]
        public async Task<ResponseMessage> PopulateDatabaseWithCommonData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                //AppDataBLL.SeedData();
            }
            catch (Exception e)
            {
               // //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("backUpDatabase")]
        public async Task<ResponseMessage> BackUpDatabase(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                commonOperationBLL.BackupDatabase();
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}