using Common.Models;
using Common.ViewModels;
using CommonBLL;
using DeviceIntegration.BLL;
using DeviceIntegration.DAL.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace DeviceIntegration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BiometricLogController : ControllerBase
    {
        private readonly BiometricLogBLL biometricLogBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public BiometricLogController(TokenExtracter tokenExtracter, BiometricLogBLL biometricLogBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.biometricLogBLL = biometricLogBLL;
        }
        [HttpPost]
        [Route("getLog")]
        public async Task<ResponseMessage> GetBiometricLog(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    BiometricDeviceLogSearchModel searchVM = JsonConvert.DeserializeObject
                        <BiometricDeviceLogSearchModel>(requestObject.Content);
                    response = await biometricLogBLL.SearchBiometricLog(searchVM, requestObject, response, token);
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
        [Route("getLogByIdAndDate")]
        public async Task<ResponseMessage> SearchBioAttendenceByEmployeeIdAndDate(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    SearchEmployeeBioAttendanceModel searchVM = JsonConvert.DeserializeObject
                        <SearchEmployeeBioAttendanceModel>(requestObject.Content);
                    response = await biometricLogBLL.SearchBioLogByIdAndDate(searchVM, response, token);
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
        [Route("searchByDate")]
        public async Task<ResponseMessage> SearchBioAttendenceByDate(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    DateTime date = JsonConvert.DeserializeObject<DateTime>(requestObject.Content);
                    response = await biometricLogBLL.SearchBioLogByDate(date, response, token);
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
        [Route("logSync")]
        public async Task<ResponseMessage> SyncDeviceLog(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response =  await biometricLogBLL.SaveLogToDatabase(response, token);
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
        [Route("saveFromExcel")]
        public async Task<ResponseMessage> SaveExcelLog(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    ExcelAttendanceLogViewModel model = JsonConvert.DeserializeObject<ExcelAttendanceLogViewModel>(requestObject.Content);
                    response = await biometricLogBLL.SaveExcelLog(model, response, token);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                string[] message = e.Message.Split(" Path");
                response.Message = message[0];
                response.StatusCode = 2;
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
