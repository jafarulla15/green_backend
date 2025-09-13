using Common.Models;
using Common.ViewModels;
using CommonBLL;
using Hostel.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Hostel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class HostelSeatAllocationAndVacantController : ControllerBase
    {
        private readonly HostelSeatAllocationAndVacantBLL hostelSeatAllocationAndVacantBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public HostelSeatAllocationAndVacantController(TokenExtracter tokenExtracter,
            HostelSeatAllocationAndVacantBLL hostelSeatAllocationAndVacantBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.hostelSeatAllocationAndVacantBLL = hostelSeatAllocationAndVacantBLL;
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
                    HostelSeatAllocationAndVacantViewModel hostelSeatAllocationAndVacantViewModel = JsonConvert.DeserializeObject
                    <HostelSeatAllocationAndVacantViewModel>(requestObject.Content);
                    response = await hostelSeatAllocationAndVacantBLL.CreateHostelSeatAllocationAndVacant
                        (hostelSeatAllocationAndVacantViewModel, response, token, accessToken);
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
                    HostelSeatAllocationAndVacantViewModel hostelSeatAllocationAndVacantViewModel = JsonConvert.DeserializeObject
                   <HostelSeatAllocationAndVacantViewModel>(requestObject.Content);
                    response = await hostelSeatAllocationAndVacantBLL.UpdateHostelSeatAllocationAndVacant
                        (hostelSeatAllocationAndVacantViewModel, response, token);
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
        [Route("delete")]
        public async Task<ResponseMessage> Delete(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await hostelSeatAllocationAndVacantBLL.DeleteHostelSeatAllocationAndVacant
                        (requestObject, response, token);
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
        [Route("search")]
        public async Task<ResponseMessage> Search(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await hostelSeatAllocationAndVacantBLL.SearchHostelSeatAllocationAndVacant(requestObject, response, token);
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
        [Route("tableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await hostelSeatAllocationAndVacantBLL.SearchHostelSeatAllocationAndVacantForTable(requestObject, response, token);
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
        [Route("searchDetails")]
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await hostelSeatAllocationAndVacantBLL.SearchDetails(
                        requestObject, response, token, accessToken);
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
        [Route("searchAddData")]
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await hostelSeatAllocationAndVacantBLL.SearchAddData(requestObject, response, token, accessToken);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
