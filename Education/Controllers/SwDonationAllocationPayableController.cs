using Common.Models;
using CommonBLL;
using Education.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Education.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SwDonationAllocationPayableController : ControllerBase
    {
        private readonly SWDonationAllocationPayableBLL sWDonationPayableBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public SwDonationAllocationPayableController(TokenExtracter tokenExtracter, SWDonationAllocationPayableBLL sWDonationPayableBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.sWDonationPayableBLL = sWDonationPayableBLL;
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
                    var result = await sWDonationPayableBLL.CreateSwDonationAllocationPayable(token, response, accessToken);
                    if (result)
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Success;
                        response.Message = "SW Donation payable created successfull.";
                    }
                    else
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Failed;
                        response.Message = "SW Donation payable created failed.";
                    }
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
        [Route("searchTableData")]
        public async Task<ResponseMessage> SearchTableData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                    response = await sWDonationPayableBLL.SearchSWDonationPaybleForTable(requestObject, response, token, accessToken);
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