using Common.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace CommonService.Functions
{
    public static class ApiHelper
    {
        //public static async Task<ResponseMessage> ApiGetAsync(string route, string accessToken)
        //{
        //    ResponseMessage response = new ResponseMessage();
        //    //string gatewayUri = "http://apigateway.gwaybd.com/api/";
        //    string gatewayUri = $"https://localhost:7002/api/";
        //    string uri = gatewayUri + route;

        //    using var client = new HttpClient();
        //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        //    var res = await client.GetAsync(uri);
        //    var result = await res.Content.ReadAsStringAsync();
        //    response = JsonConvert.DeserializeObject<ResponseMessage>(result);
        //    return response;
        //}
        public static async Task<ReturnType> ApiPostAsync<ReturnType>(string body, string route, string accessToken) where ReturnType : class
        {
            Type type = typeof(ReturnType);
            var objInstance = Activator.CreateInstance(type);
            //string gatewayUri = "http://apigateway.gwaybd.com/api/";
            string gatewayUri = $"https://localhost:7002/api/";
            string uri = gatewayUri + route;
            RequestMessage request = new RequestMessage()
            {
                Content = body
            };
            var json = JsonConvert.SerializeObject(request);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var res = await client.PostAsync(uri, data);
            var result = await res.Content.ReadAsStringAsync();
            ResponseMessage response = JsonConvert.DeserializeObject<ResponseMessage>(result);
            if (response != null && response.ResponseObj != null)
                return JsonConvert.DeserializeObject<ReturnType>(response.ResponseObj.ToString());
            else if (type.IsGenericType && typeof(List<>) == type.GetGenericTypeDefinition())
                return (ReturnType)objInstance;
            else
                return null;
        }
    }
}
