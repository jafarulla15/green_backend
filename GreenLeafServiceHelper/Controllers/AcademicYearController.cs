using CommonBLL;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.ViewModels;
using GreenLeafServiceHelperBLL;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace GreenLeafServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicYearController : ControllerBase
    {
        private readonly AcademicYearBLL academicYearBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;

        public AcademicYearController(TokenExtracter tokenExtracter, AcademicYearBLL academicYearBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.academicYearBLL = academicYearBLL;
        }
        [HttpPost]
        [Route("save")]
        public async Task<ResponseMessage> Save(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    AcademicYearViewModel academicYearViewModel = JsonConvert.DeserializeObject
                    <AcademicYearViewModel>(requestObject.Content);
                    response = await academicYearBLL.CreateAcademicYear(academicYearViewModel, response, token, this.Request);
                }
                else
                {
                    tokenExtracter.UnauthorizedUser(response);
                }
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
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    AcademicYearViewModel academicYearViewModel = JsonConvert.DeserializeObject
                    <AcademicYearViewModel>(requestObject.Content);
                    response = await academicYearBLL.UpdateAcademicYear(academicYearViewModel, response, token, this.Request);
                }
                else
                {
                    tokenExtracter.UnauthorizedUser(response);
                }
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
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    response = await academicYearBLL.DeleteAcademicYear(requestObject, response, token, this.Request);
                }
                else
                {
                    tokenExtracter.UnauthorizedUser(response);
                }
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
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    response = await academicYearBLL.SearchAcademicYear(requestObject, response, token, this.Request);
                }
                else
                {
                    tokenExtracter.UnauthorizedUser(response);
                }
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
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    response = await academicYearBLL.searchAcademicYearForTable(requestObject, response, token);
                }
                else
                {
                    tokenExtracter.UnauthorizedUser(response);
                }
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
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    response = await academicYearBLL.SearchDetails(requestObject, response, token);
                }
                else
                {
                    tokenExtracter.UnauthorizedUser(response);
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        [HttpPost]
        [Route("addData")]
        public async Task<ResponseMessage> SearchAcademicYearAddData(RequestMessage requestObject)
        {
            ResponseMessage response = new ResponseMessage();
            try
            {
                token = await tokenExtracter.ExtractTokenAsync(User);
                if (token != null)
                {
                    response = await academicYearBLL.SearchAddData(requestObject, response, token);
                }
                else
                {
                    tokenExtracter.UnauthorizedUser(response);
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}