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
    public class SwDonationPayableController : ControllerBase
    {
        private readonly SwDonationPayableBLL donationPayableBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public SwDonationPayableController(TokenExtracter tokenExtracter, SwDonationPayableBLL donationPayableBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.donationPayableBLL = donationPayableBLL;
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
                    var result = await donationPayableBLL.CreateDonationPayable(token, accessToken);
                    if (result)
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Success;
                        response.Message = "Donation payable created successfully.";
                    }
                    else
                    {
                        response.StatusCode = (byte)CommonBLL.StatusCode.Failed;
                        response.Message = "Donation payable created failed.";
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
                    response = await donationPayableBLL.SearchDoantionPaybleForTable(requestObject, response, token);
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