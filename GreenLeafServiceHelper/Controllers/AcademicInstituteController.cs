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
    public class AcademicInstituteController : ControllerBase
    {
        private readonly AcademicInstituteBLL academicInstituteBLL;
        UserAuthorization token; private readonly TokenExtracter tokenExtracter;
        public AcademicInstituteController(TokenExtracter tokenExtracter, AcademicInstituteBLL academicInstituteBLL)
        {
            this.tokenExtracter = tokenExtracter;
            this.academicInstituteBLL = academicInstituteBLL;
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
                    AcademicInstituteViewModel academicInstituteViewModel = JsonConvert.DeserializeObject
                   <AcademicInstituteViewModel>(requestObject.Content);
                    response = await academicInstituteBLL.CreateAcademicInstitute(academicInstituteViewModel, response, token, this.Request);
                }
                else
                {
                    //Unauthorized();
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
                    AcademicInstituteViewModel academicInstituteViewModel = JsonConvert.DeserializeObject
                    <AcademicInstituteViewModel>(requestObject.Content);
                    response = await academicInstituteBLL.UpdateAcademicInstitute(academicInstituteViewModel, response, token, this.Request);
                }
                else
                    tokenExtracter.UnauthorizedUser(response);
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
                    response = await academicInstituteBLL.DeleteAcademicInstitute(requestObject, response, token, this.Request);
                else
                    tokenExtracter.UnauthorizedUser(response);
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
                    response = await academicInstituteBLL.SearchAcademicInstitute(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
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
                    response = await academicInstituteBLL.SearchAcademicInstituteForTable(requestObject, response, token);
                else
                    tokenExtracter.UnauthorizedUser(response);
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
                    response = await academicInstituteBLL.SearchDetails(requestObject, response, token, this.Request);
                else
                    tokenExtracter.UnauthorizedUser(response);
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}