using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelperBLL
{
    public class AcademicInstituteBLL
    {
        private readonly IRepository<AcademicInstitute> academicInstituteRepository;
        private readonly IRepository<User> userRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;
        AuditLog auditLog = new AuditLog();
        public AcademicInstituteBLL(IRepository<AcademicInstitute> academicInstituteRepository, IRepository<User> userRepository,
            IRepository<Institute> instituteRepository, IRepository<Campus> campusRepository)
        {
            this.academicInstituteRepository = academicInstituteRepository;
            this.userRepository = userRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
        }
        public async Task<ResponseMessage> CreateAcademicInstitute(AcademicInstituteViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<AcademicInstitute>(await
                    academicInstituteRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                AcademicInstitute academicInstitute = new AcademicInstitute();
                academicInstitute.Id = codeAndId.Id + 1;
                academicInstitute.InstituteId = token.InstituteID;
                academicInstitute.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                academicInstitute.AcademicInstituteNo = codeAndId.No;
                academicInstitute.AcademicInstituteName = model.AcademicInstituteName;
                academicInstitute.Address = model.Address;
                academicInstitute.Status = (byte)Status.Active;
                (academicInstitute, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<AcademicInstitute>("Create", academicInstitute, token);
                AcademicInstitute result = await academicInstituteRepository.AddAsync(academicInstitute);
                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Academic Institute: Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Academic Institute Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Academic Institute! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateAcademicInstitute(AcademicInstituteViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                AcademicInstitute academicInstitute = await academicInstituteRepository.GetAsync((long)model.Id);
                AcademicInstitute oldAcademicInstitute = HistoryDetector.CloneObject<AcademicInstitute>(academicInstitute);
                if (academicInstitute != null)
                {
                    bool isChanges = false;
                    academicInstitute.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    academicInstitute.AcademicInstituteName = model.AcademicInstituteName;
                    academicInstitute.Address = model.Address;

                    academicInstitute = HistoryDetector.ObjectChangeDetector<AcademicInstitute>
                        (oldAcademicInstitute, academicInstitute, token, out isChanges, auditLog);
                    if (isChanges)
                    {
                        AcademicInstitute result = await academicInstituteRepository.UpdateAsync(academicInstitute);
                        response.ResponseObj = result;
                        auditLog.Result = "Success";
                        response.Message = "Academic Institute Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Update Academic Institute Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteAcademicInstitute(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    AcademicInstitute academicInstitute = await academicInstituteRepository.GetAsync(id);
                    if (academicInstitute != null)
                    {
                        await academicInstituteRepository.DeleteAsync(academicInstitute);
                        auditLog.Action = "Academic Institute:Delete record with id " + academicInstitute.Id;
                        auditLog.Result = "Success";
                        response.Message = "Academic Institute Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = academicInstitute;
                    }
                    else
                    {
                        auditLog.Result = "Failed";
                        response.Message = "Not found any Academic Institute";
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchAcademicInstitute(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (token.UserRoles.Count > 0)
                {
                    List<AcademicInstitute> academicInstitutes = new List<AcademicInstitute>();
                    AcademicInstitute academicInstitute = null;
                    long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        if (id > 0)
                        {
                            academicInstitute = await academicInstituteRepository.GetAsync(id);
                        }
                        else
                        {
                            var institutes = await academicInstituteRepository.GetAsync();
                            academicInstitutes = institutes.ToList();
                        }

                    }
                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        if (id > 0)
                        {
                            academicInstitute = await academicInstituteRepository.FilterOneAsync(x =>
                            x.Id == id && x.InstituteId == token.InstituteID);
                        }
                        else
                        {
                            academicInstitutes = await academicInstituteRepository.FilterListAsync(x =>
                            x.InstituteId == token.InstituteID);
                        }
                    }
                    else
                    {
                        if (id > 0)
                        {
                            academicInstitute = await academicInstituteRepository.FilterOneAsync(x =>
                            x.Id == id && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                        }
                        else
                        {
                            academicInstitutes = await academicInstituteRepository.FilterListAsync(x =>
                            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                        }
                    }
                    if (academicInstitute != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = AsignDataToacAdemicInstituteViewModel(academicInstitute);
                    }
                    if (academicInstitutes.Count > 0)
                    {
                        List<AcademicInstituteViewModel> academicInstituteViewModels = new List<AcademicInstituteViewModel>();
                        foreach (AcademicInstitute item in academicInstitutes)
                        {
                            AcademicInstituteViewModel academicInstituteViewModel = AsignDataToacAdemicInstituteViewModel(item);
                            academicInstituteViewModels.Add(academicInstituteViewModel);
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = academicInstituteViewModels;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

        public async Task<ResponseMessage> SearchAcademicInstituteForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<AcademicInstitute> academicInstitutes, long count) = await TableDataProvider.GetTableData2<AcademicInstitute>(request.Content, token);
                List<AcademicInstituteDetailsViewModel> academicInstituteDetailsViewModels = new List<AcademicInstituteDetailsViewModel>();

                if (academicInstitutes.Count > 0)
                {
                    foreach (AcademicInstitute academicInstitute in academicInstitutes)
                    {
                        AcademicInstituteDetailsViewModel academicInstituteDetailsViewModel = new AcademicInstituteDetailsViewModel
                        {
                            Id = academicInstitute.Id,
                            InstituteNo = academicInstitute.AcademicInstituteNo,
                            AcademicInstituteName = academicInstitute.AcademicInstituteName,
                            Address = academicInstitute.Address,
                            InstituteId = academicInstitute.InstituteId,
                            InstituteName = academicInstitute.InstituteId > 0 ? instituteRepository.Get(academicInstitute.InstituteId).InstituteName : null,
                            CampusName = academicInstitute.CampusId > 0 ? campusRepository.Get(academicInstitute.CampusId).CampusName : null,
                            CampusId = academicInstitute.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(academicInstitute.Status),
                            Status = academicInstitute.Status
                        };
                        academicInstituteDetailsViewModels.Add(academicInstituteDetailsViewModel);
                    }

                    response.StatusCode = (byte)StatusCode.Success;
                }
                response.ResponseObj = new
                {
                    data = academicInstituteDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, AcademicInstitute>(request.Content, "Status", token)
                };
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
                    AcademicInstitute academicInstitute = await academicInstituteRepository.GetAsync(id);

                    if (academicInstitute != null && DataController.IsReturnable(academicInstitute, token))
                    {
                        AcademicInstituteDetailsViewModel academicInstituteViewModel = new AcademicInstituteDetailsViewModel
                        {
                            Id = academicInstitute.Id,
                            InstituteNo = academicInstitute.AcademicInstituteNo,
                            AcademicInstituteName = academicInstitute.AcademicInstituteName,
                            Address = academicInstitute.Address,
                            ActionHistory = HistoryDetector.GetHistory(academicInstitute.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(academicInstitute.Status)
                        };
                        response.ResponseObj = academicInstituteViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Academic Institute";
                }
                auditLog.Result = "Success";
                auditLog.Action = "Academic Institute:Search Details for id " + id;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public AcademicInstituteViewModel AsignDataToacAdemicInstituteViewModel(AcademicInstitute academicInstitute)
        {
            AcademicInstituteViewModel academicInstituteViewModel = new AcademicInstituteViewModel()
            {
                Id = academicInstitute.Id,
                InstituteId = academicInstitute.InstituteId,
                CampusId = academicInstitute.CampusId,
                InstituteNo = academicInstitute.AcademicInstituteNo,
                Address = academicInstitute.Address,
                AcademicInstituteName = academicInstitute.AcademicInstituteName,
                Status = academicInstitute.Status,

            };
            return academicInstituteViewModel;
        }
    }
}
