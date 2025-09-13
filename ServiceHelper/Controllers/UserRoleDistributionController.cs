using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ServiceHelper.BLL;
using ServiceHelper.Common;

namespace ServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleDistributionController : ControllerBase
    {
        private readonly UserRoleDistributionBLL userRoleDistributionBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public UserRoleDistributionController(TokenExtracter tokenExtracter, UserRoleDistributionBLL userRoleDistributionBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.userRoleDistributionBLL = userRoleDistributionBLL;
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
                    UserRoleDistributionAddDataViewModel userRoleDistributionAddDataViewModel =
                    JsonConvert.DeserializeObject<UserRoleDistributionAddDataViewModel>(requestObject.Content);
                    response = await userRoleDistributionBLL.SaveUserRoleDistribution
                        (userRoleDistributionAddDataViewModel, response, token);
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
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    UserRoleDistributionAddDataViewModel userRoleDistributionAddDataViewModel =
                    JsonConvert.DeserializeObject<UserRoleDistributionAddDataViewModel>(requestObject.Content);
                    response = await userRoleDistributionBLL.UpdateUserRoleDistribution(userRoleDistributionAddDataViewModel, response, token);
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
        [Route("addData")]
        public async Task<ResponseMessage> SearchUserRoleDistributionAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await userRoleDistributionBLL.SearchUserRoleDistributionAddData(requestObject, response, token);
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