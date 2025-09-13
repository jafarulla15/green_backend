using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelper
{
    public class ExceptionLoggerBLL
    {
        private readonly IRepository<Exceptions> exceptionsRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;
        AuditLog auditLog = new AuditLog();
        public ExceptionLoggerBLL(IRepository<Exceptions> exceptionsRepository,
            IRepository<Institute> instituteRepository, IRepository<Campus> campusRepository)
        {
            this.exceptionsRepository = exceptionsRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
        }
        public async Task<ResponseMessage> SearchExceptionsForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<Exceptions> exceptions, long count) = await TableDataProvider.GetTableData2<Exceptions>(request.Content, token);
                List<ExceptionsViewModel> exceptionsViewModels = new List<ExceptionsViewModel>();
                if (exceptions.Count > 0)
                {
                    foreach (Exceptions exception in exceptions)
                    {
                        ExceptionsViewModel exceptionsViewModel = new ExceptionsViewModel
                        {
                            Id = exception.Id,
                            Message = exception.Message,
                            InnerMessage = exception.InnerMessage,
                            StackTrace = exception.StackTrace,
                            BllName = exception.BllName,
                            ExceptionTimeString = Formater.FormatDateTimeddMMyyyyHHMMSSmm(exception.ExceptionTime),
                            InstituteId = exception.InstituteId,
                            InstituteName = exception.InstituteId > 0 ? instituteRepository.Get(exception.InstituteId).InstituteName : null,
                            CampusName = exception.CampusId > 0 ? campusRepository.Get(exception.CampusId).CampusName : null,
                            CampusId = exception.CampusId,
                        };
                        exceptionsViewModels.Add(exceptionsViewModel);
                    }
                    response.ResponseObj = new { data = exceptionsViewModels, numberOfRow = count };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exceptions";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    Exceptions exception = await exceptionsRepository.GetAsync(id);
                    if (exception != null)
                    {
                        ExceptionsViewModel exceptionsViewModel = new ExceptionsViewModel
                        {
                            Id = exception.Id,
                            Message = exception.Message,
                            InnerMessage = exception.InnerMessage,
                            StackTrace = exception.StackTrace,
                            BllName = exception.BllName,
                            ExceptionTimeString = Formater.FormatDateTimeddMMyyyyHHMMSSmm(exception.ExceptionTime),
                            InstituteId = exception.InstituteId,
                            InstituteName = exception.InstituteId > 0 ? instituteRepository.Get(exception.InstituteId).InstituteName : null,
                            CampusName = exception.CampusId > 0 ? campusRepository.Get(exception.CampusId).CampusName : null,
                            CampusId = exception.CampusId,
                        };
                        response.ResponseObj = exceptionsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exception!";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Exceptions:Search Details for id " + id;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
    }
}
