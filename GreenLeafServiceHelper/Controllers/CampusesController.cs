using CommonBLL;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.ViewModels;
using GreenLeafServiceHelperBLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace GreenLeafServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampusesController : ControllerBase
    {
        private readonly CampusesBLL campusesBLL;
        private readonly IWebHostEnvironment hostingEnvironment;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public CampusesController(TokenExtracter tokenExtracter, CampusesBLL campusesBLL, IWebHostEnvironment hostingEnvironment)
        {
            this.tokenExtracter = tokenExtracter;
            this.campusesBLL = campusesBLL;
            this.hostingEnvironment = hostingEnvironment;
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
                {
                    CampusesViewModel campusesViewModel = JsonConvert.DeserializeObject<CampusesViewModel>(requestObject.Content);
                    response = await campusesBLL.CreateCampus(campusesViewModel, response, token, hostingEnvironment, Request);
                }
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
        [Route("search")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    response = await campusesBLL.SearchCampuses(requestObject, response, token);
                    // publisher.Publish(JsonConvert.SerializeObject(response), "campus.id", null);
                }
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
        [Route("searchDetails")]
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    response = await campusesBLL.SearchDetails(requestObject, response, token, Request);
                }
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
                {
                    CampusesViewModel campusesViewModel = JsonConvert.DeserializeObject<CampusesViewModel>(requestObject.Content);
                    response = await campusesBLL.UpdateCampus(campusesViewModel, response, token, hostingEnvironment, Request);
                }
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
        [Route("searchTableData")]
        public async Task<ResponseMessage> searchCampusesForTable(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                    response = await campusesBLL.searchCampusesForTable(response, token);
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
                    response = await campusesBLL.DeleteCampus(requestObject, response, token, Request);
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
        [Route("logInfoSearch")]
        public async Task<UserInfoViewModel> SearchlogInfo(RequestMessage requestObject)
        {
            UserInfoViewModel userInfoViewModel = null;
            ResponseMessage response = new ResponseMessage();
            try
            {
                //token = await tokenExtracter.ExtractTokenAsync(User);
                //if (token != null)
                //{
                    //response = await campusesBLL.SearchCampuses(requestObject, response, token);
                    return await campusesBLL.SearchlogInfo(requestObject);
                    //publisher.Publish(JsonConvert.SerializeObject(response), "campus.id", null);
                //}
                //else
                //    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return userInfoViewModel;
        }
    }
}