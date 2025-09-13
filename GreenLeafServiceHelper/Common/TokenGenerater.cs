using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using Newtonsoft.Json;

namespace CommonBLL
{
    public class TokenGenerater
    {
        public static string GenerateToken(User users, LoginInfo loginInfo)
        {
            UserAuthorization token = new UserAuthorization();
            //token.SessionID = loginInfo.Id;
            //token.UserName = users.UserName;
            //token.UserID = users.Id;
            //token.IPAddress = loginInfo.Ipaddress;
            //token.Surname = users.Surname;
            //token.InstituteID = users.InstituteId;
            //token.CampusID = users.CampusId;
            string authStr = JsonConvert.SerializeObject(token);
            return Encrypter.Encrypt(authStr);
        }
    }
}
