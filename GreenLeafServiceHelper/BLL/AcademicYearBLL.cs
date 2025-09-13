using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelperBLL
{
    public class AcademicYearBLL
    {
        private readonly IRepository<AcademicYear> academicYearRepository;
        private readonly IRepository<User> userRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;

        public AcademicYearBLL(IRepository<AcademicYear> academicYearRepository, IRepository<User> userRepository,
            IRepository<Institute> instituteRepository, IRepository<Campus> campusRepository)
        {
            this.academicYearRepository = academicYearRepository;
            this.userRepository = userRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
        }
        public async Task<ResponseMessage> CreateAcademicYear(AcademicYearViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            var auditLog = new AuditLog();
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<AcademicYear>
                    (await academicYearRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                AcademicYear academicYear = new AcademicYear();
                academicYear.Id = codeAndId.Id + 1;
                academicYear.AcademicYearNo = codeAndId.No;
                academicYear.InstituteId = token.InstituteID;
                academicYear.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                academicYear.YearName = model.YearName;
                academicYear.StartDate = model.StartDate;
                academicYear.EndDate = model.EndDate;
                academicYear.Status = (byte)Status.Active;
                academicYear.Admissible = model.Admissible;
                (academicYear, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<AcademicYear>("Create", academicYear, token);
                AcademicYear result = await academicYearRepository.AddAsync(academicYear);
                if (result != null)
                {
                    response.ResponseObj = result;
                    auditLog.Action = "Academic Year:Create record with id " + result.Id;
                    auditLog.Result = "Success";
                    response.Message = "Academic Year Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                auditLog.Result = "Exception";
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Academic Year! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateAcademicYear(AcademicYearViewModel model,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            var auditLog = new AuditLog();
            try
            {
                AcademicYear academicYear = await academicYearRepository.GetAsync((long)model.Id);
                AcademicYear oldAcademicYear = HistoryDetector.CloneObject<AcademicYear>(academicYear);
                if (academicYear != null)
                {
                    bool isChanges = false;
                    academicYear.Status = model.Status > 0 ? (byte)model.Status : academicYear.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (academicYear, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<AcademicYear>(model.ActionName, academicYear, token);
                    }
                    else
                    {
                        academicYear.CampusId = model.CampusId > 0 ? (long)model.CampusId : academicYear.CampusId;
                        academicYear.YearName = model.YearName;
                        academicYear.StartDate = model.StartDate;
                        academicYear.EndDate = model.EndDate;
                        academicYear.Admissible = model.Admissible;

                        HistoryDetector.ObjectChangeDetector<AcademicYear>(oldAcademicYear, academicYear, token, out isChanges, auditLog);
                    }
                    if (isChanges)
                    {
                        AcademicYear result = await academicYearRepository.UpdateAsync(academicYear);
                        response.ResponseObj = result;
                        if (model.ActionName != null)
                        {
                            response.Message = AppHelper.GetResponseMessage<AcademicYear>(model.ActionName);
                        }
                        else
                        {
                            auditLog.Result = "Success";
                            response.Message = "Academic Year updated successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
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
                auditLog.Result = "Exception";
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Academic Year Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteAcademicYear(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            var auditLog = new AuditLog();
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    AcademicYear academicYear = await academicYearRepository.GetAsync(id);
                    if (academicYear != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<AcademicYear>(academicYear))
                        {
                            await academicYearRepository.DeleteAsync(academicYear);
                            auditLog.Action = "Academic Year:Delete record with id " + academicYear.Id;
                            auditLog.Result = "Success";
                            response.Message = "Academic Year Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = academicYear;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            auditLog.Result = "Failed";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Academic Year";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                auditLog.Result = "Exception";
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> SearchAcademicYear(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            var auditLog = new AuditLog();
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    AcademicYear academicYear = await academicYearRepository.GetAsync(id);
                    if (academicYear != null && DataController.IsReturnable(academicYear, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = academicYear;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<AcademicYear> academicYears = await DataController.GetDataList<AcademicYear>(token);
                    if (academicYears.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = academicYears;
                    }
                    else
                    {
                        response.Message = "Not found any academic year";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                auditLog.Action = "Academic Year:Search";
                auditLog.Result = "Success";
            }
            catch (Exception e)
            {
                auditLog.Result = "Exception";
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }

        public async Task<ResponseMessage> searchAcademicYearForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<AcademicYear> academicYears, long count) = await TableDataProvider.GetTableData2<AcademicYear>(request.Content, token);
                List<AcademicYearDetailsViewModel> academicYearDetailsViewModels = new List<AcademicYearDetailsViewModel>();
                if (academicYears.Count > 0)
                {
                    foreach (AcademicYear academicYear in academicYears)
                    {
                        AcademicYearDetailsViewModel academicYearDetailsViewModel = new AcademicYearDetailsViewModel
                        {
                            Id = academicYear.Id,
                            AcademicYearNo = academicYear.AcademicYearNo,
                            YearName = academicYear.YearName,
                            StartDate = academicYear.StartDate,
                            EndDate = academicYear.EndDate,
                            StartDateString = Formater.FormatDateddMMyyyy(academicYear.StartDate),
                            EndDateString = Formater.FormatDateddMMyyyy(academicYear.EndDate),
                            InstituteId = academicYear.InstituteId,
                            InstituteName = academicYear.InstituteId > 0 ? instituteRepository.Get(academicYear.InstituteId).InstituteName : null,
                            CampusName = academicYear.CampusId > 0 ? campusRepository.Get(academicYear.CampusId).CampusName : null,
                            CampusId = academicYear.CampusId,
                            Status = academicYear.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(academicYear.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(academicYear)
                        };
                        academicYearDetailsViewModels.Add(academicYearDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = academicYearDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, AcademicYear>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    AcademicYear academicYear = await academicYearRepository.GetAsync(id);

                    if (academicYear != null)
                    {
                        AcademicYearDetailsViewModel academicYearViewModel = new AcademicYearDetailsViewModel
                        {
                            Id = academicYear.Id,
                            YearName = academicYear.YearName,
                            StartDateString = Formater.FormatDateddMMyyyy(academicYear.StartDate),
                            EndDateString = Formater.FormatDateddMMyyyy(academicYear.EndDate),
                            StatusName = Formater.GetEnumValueDescription<Status>(academicYear.Status),
                            ActionHistory = HistoryDetector.GetHistory(academicYear.ActionHistory, userRepository)
                        };
                        response.ResponseObj = academicYearViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Academic Year";
                }
            }

            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            var auditLog = new AuditLog();
            try
            {
                List<AcademicYear> academicYears = await DataController.GetDataList<AcademicYear>(token);

                academicYears = academicYears.Where(x => x.Status == (byte)Status.Active).ToList();
                academicYears = academicYears.OrderBy(x => x.EndDate).ToList();
                var campuses = await campusRepository.FilterListAsync(x => x.InstituteId == token.InstituteID);
                response.ResponseObj = new
                {
                    lastAcademicYear = academicYears.LastOrDefault(),
                    campuses = campuses,
                    lastDate = academicYears.LastOrDefault().EndDate.AddDays(1)
                };
            }
            catch (Exception e)
            {
            }
            return response;
        }
        public async Task<ResponseMessage> GetAcademicYearsByTableName(RequestMessage requestMessage,
           ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<AcademicYear> academicYears = await DataController.GetDataList<AcademicYear>(token);

                academicYears = academicYears.Where(x => x.Status == (byte)Status.Active).ToList();
                academicYears = academicYears.OrderBy(x => x.EndDate).ToList();
                var campuses = await campusRepository.FilterListAsync(x => x.InstituteId == token.InstituteID);
                response.ResponseObj = new { lastAcademicYear = academicYears.LastOrDefault(), campuses = campuses };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public AcademicYearViewModel AsignDataToAcademicYearViewModel(AcademicYear academicYear)
        {
            AcademicYearViewModel academicYearViewModel = new AcademicYearViewModel()
            {
                Id = academicYear.Id,
                InstituteId = academicYear.InstituteId,
                CampusId = academicYear.CampusId,
                YearName = academicYear.YearName,
                StartDate = academicYear.StartDate,
                EndDate = academicYear.EndDate,
                Status = academicYear.Status
            };
            return academicYearViewModel;
        }
    }
}
