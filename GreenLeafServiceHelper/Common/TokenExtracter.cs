using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;

namespace CommonBLL
{
    public class TokenExtracter
    {
        //private readonly IRepository<User> userManager;
        //private readonly IRepository<LoginInfo> loginInfoRepository;

        // public TokenExtracter(IRepository<User> userManager, IRepository<LoginInfo> loginInfoRepository)
        //{
        //this.userManager = userManager;
        //this.loginInfoRepository = loginInfoRepository;
        //}
        public async Task<UserAuthorization> ExtractTokenAsync(ClaimsPrincipal claims)
        {
            try
            {
                if (claims.Claims.FirstOrDefault() != null)
                {
                    long id = Convert.ToInt64(claims.Claims.First(c => c.Type == "id").Value);

                    RequestMessage message = new RequestMessage();
                    message.Content = JsonConvert.SerializeObject(id);
                    //HttpClient httpClient = new HttpClient();
                    string baseUri = $"https://localhost:7192/api/User/loginInfo";
                    var json = JsonConvert.SerializeObject(message);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");
                    using var client = new HttpClient();
                    var res = await client.PostAsync(baseUri, data);
                    var result = res.Content.ReadAsStringAsync().Result;
                    LoginInfoViewModel logData = JsonConvert.DeserializeObject<LoginInfoViewModel>(result);

                    //User user = await userManager.GetAsync(id);
                    //LoginInfo loginInfo = loginInfoRepository.GetAsync().Result.Where(x => x.UserId == id).LastOrDefault();
                    User user = logData.User;
                    LoginInfo loginInfo = logData.LoginInfo;
                    if (user != null && loginInfo != null)
                    {
                        UserAuthorization applicationUser = new UserAuthorization
                        {
                            UserID = user.Id,
                            InstituteID = user.InstituteId != 0 ? user.InstituteId : 0,
                            CampusID = user.CampusId != 0 ? user.CampusId : 0,
                            UserName = user.FullName,
                            SessionID = loginInfo.Id,
                            UserRoles = user.UserRoles != null ? JsonConvert.DeserializeObject<List<long>>(user.UserRoles) : new List<long>()
                        };
                        return applicationUser;
                    }
                }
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
