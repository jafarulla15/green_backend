using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ServiceHelper.BLL;
using ServiceHelper.Common;

namespace ServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class UserController : ControllerBase
    {
        private readonly TokenExtracter tokenExtracter;
        private readonly UserBLL userBLL; UserAuthorization token;
        public UserController(UserBLL userBLL, TokenExtracter tokenExtracter)
        {
            this.tokenExtracter = tokenExtracter;
            this.userBLL = userBLL;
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
                    CreateRequestToVarifyViewModel createRequestToVarifyViewModel = JsonConvert.DeserializeObject<CreateRequestToVarifyViewModel>(requestObject.Content);
                    response = await userBLL.CreateUser(createRequestToVarifyViewModel, response);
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
                    UserViewModel userViewModel = JsonConvert.DeserializeObject<UserViewModel>(requestObject.Content);
                    response = await userBLL.UpdateUser(userViewModel, response, token);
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
        [Route("delete")]
        public async Task<ResponseMessage> Delete(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await userBLL.DeleteUser(requestObject, response, token);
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
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await userBLL.SearchUser(requestObject, response, token);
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
        [Route("searchProfile")]
        public async Task<ResponseMessage> SearchProfile(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await userBLL.UserProfile(requestObject, response, token);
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
        [Route("tableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await userBLL.SearchUserForTable(requestObject, response, token);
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
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await userBLL.SearchDetails(requestObject, response, token, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("searchUserToVarify")]
        public async Task<ResponseMessage> SearchUserToVarify(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                //token = await tokenExtracter.ExtractTokenAsync(accessToken);
                //if (token != null)
                    response = await userBLL.SearchUserToVarify(requestObject, response, token);
                //else
                //    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("generatePasswordResetLink")]
        [AllowAnonymous]
        public async Task<ResponseMessage> GeneratePasswordResetLink(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                PasswordChangeViewModel passwordChangeViewModel = JsonConvert.DeserializeObject<PasswordChangeViewModel>(requestObject.Content);
                response = await userBLL.GeneratePasswordResetLink(passwordChangeViewModel, response, token);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("checkCurrentPassword")]
        public async Task<ResponseMessage> CheckCurrentPassword(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    PasswordChangeViewModel passwordChangeViewModel =
                    JsonConvert.DeserializeObject<PasswordChangeViewModel>(requestObject.Content);
                    response = await userBLL.CheckCurrentPassword(passwordChangeViewModel, response, token);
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
        [Route("changePassword")]
        public async Task<ResponseMessage> ChangePassword(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    PasswordChangeViewModel passwordChangeViewModel =
                    JsonConvert.DeserializeObject<PasswordChangeViewModel>(requestObject.Content);
                    response = await userBLL.ChangePassword(passwordChangeViewModel, response, token);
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
        [AllowAnonymous]
        [HttpPost]
        [Route("forgetPassword")]
        public async Task<ResponseMessage> ForgetPassword(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                PasswordChangeViewModel passwordChangeViewModel =
                    JsonConvert.DeserializeObject<PasswordChangeViewModel>(requestObject.Content);
                response = await userBLL.ForgetPassword(passwordChangeViewModel, response, token);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("login")]
        public async Task<ResponseMessage> Login(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                response = await userBLL.Login(User, response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("changeEmail")]
        public async Task<ResponseMessage> ChangeEmail(RequestMessage message)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                response = await userBLL.ChangeEmailAddress(message, response, accessToken);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpGet]
        [Route("logout")]
        public async Task<ResponseMessage> Logout()
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                if (await userBLL.Logout(User) == 0)
                {
                    response.StatusCode = (byte)CommonBLL.StatusCode.Failed;
                    response.Message = "Logout failed";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Logout failed";
            }
            return response;
        }
        [HttpPost]
        [Route("userInfo")]
        [Authorize]
        public async Task<ResponseMessage> GetUserInfo()
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                response.ResponseObj = await userBLL.GetuserInfo(User);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Logout failed";
            }
            return response;
        }
        [HttpPost]
        [Route("searchWithTypeIdPersonId")]
        [Authorize]
        public async Task<ResponseMessage> GetUserByUserTypeIdPersonId(RequestMessage request)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await userBLL.SearchUserByUserTypePersonId(request, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Logout failed";
            }
            return response;
        }
    }
}