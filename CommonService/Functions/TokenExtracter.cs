using Common.Models;
using CommonService.Functions;
using MassTransit;
using Newtonsoft.Json;
using System.Security.Claims;
namespace CommonBLL
{
    public class TokenExtracter
    {
        public async Task<UserAuthorization> ExtractTokenAsync(string accessToken)
        {
            try
            {
                UserAuthorization userAuthorization = await ApiHelper.ApiPostAsync<UserAuthorization>("0", "User/userInfo", accessToken);
                return userAuthorization;
            }
            catch (Exception e)
            {

            }
            return null;
        }
        public ResponseMessage UnauthorizedUser(ResponseMessage response)
        {
            response.Message = "Your authorization failed!. Please Login";
            response.StatusCode = (int)StatusCode.Unauthorized;
            return response;
        }
    }
}
