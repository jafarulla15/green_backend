using Common.Models;
using CommonBLL;
using Inventory.BLL;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InventoryCustomerLedgerController : ControllerBase
    {
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        private readonly InventoryCustomerLedgerBLL inventoryCustomerLedgerBLL;

        public InventoryCustomerLedgerController(TokenExtracter tokenExtracter, InventoryCustomerLedgerBLL inventoryCustomerLedgerBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.inventoryCustomerLedgerBLL = inventoryCustomerLedgerBLL;
        }
        [HttpPost]
        [Route("customerLedger")]
        public async Task<ResponseMessage> GetLedger(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await inventoryCustomerLedgerBLL.GetCustomerLedger(response, token);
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
        [Route("customerStatement")]
        public async Task<ResponseMessage> GetStatement(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                var accessToken = await HttpContext.GetTokenAsync("access_token");
                token = await tokenExtracter.ExtractTokenAsync(accessToken);
                if (token != null)
                {
                    response = await inventoryCustomerLedgerBLL.GetCustomerStatement(requestObject, response, token);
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
    }
}
