using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelper.ViewModels;
using Newtonsoft.Json;

namespace GreenLeafServiceHelper
{
    public class SubjectBLL
    {
        private readonly IRepository<Campus> campusesRepository;
        private readonly IRepository<User> userRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Subject> subjectRepository;
        AuditLog auditLog = new AuditLog();
        public SubjectBLL(IRepository<Campus> campusesRepository, IRepository<User> userRepository,
            IRepository<Institute> instituteRepository, IRepository<Subject> subjectRepository)
        {
            this.campusesRepository = campusesRepository;
            this.userRepository = userRepository;
            this.instituteRepository = instituteRepository;
            this.subjectRepository = subjectRepository;
        }

        public async Task<ResponseMessage> CreateSubject(SubjectViewModel model, ResponseMessage response, UserAuthorization token,
            HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Subject>(await subjectRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID, model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                    Subject subject = new Subject();
                    subject.Id = codeAndId.Id + 1;
                    subject.SubjectName = model.SubjectName;
                    subject.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID;
                    subject.SubjectNo = codeAndId.No;
                    subject.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    subject.Status = (byte)Status.Active;
                    (subject, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Subject>("Create", subject, token);
                    Subject result = await subjectRepository.AddAsync(subject);
                    if (result != null)
                    {
                        response.ResponseObj = result;
                        auditLog.Action = "Subject:Create record with id " + result.Id;
                        auditLog.Result = "Success";
                        response.Message = "Subject has been created successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Create Subjects! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> UpdateSubject(SubjectViewModel model, ResponseMessage response,
            UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                if (model != null)
                {
                    Subject subject = await subjectRepository.GetAsync((long)model.Id);
                    Subject oldSubject = HistoryDetector.CloneObject<Subject>(subject);
                    if (subject != null)
                    {
                        subject.InstituteId = model.InstituteId > 0 ? (long)model.InstituteId : subject.InstituteId;
                        subject.CampusId = model.CampusId > 0 ? (long)model.CampusId : subject.CampusId;
                        if (model.IsRowAction)
                        {
                            subject.Status = (byte)model.Status;
                        }
                        else
                        {
                            subject.SubjectName = model.SubjectName;
                        }
                        subject = HistoryDetector.ObjectChangeDetector<Subject>(oldSubject, subject, token, out bool isChanges, auditLog);
                        if (isChanges)
                        {
                            Subject result = await subjectRepository.UpdateAsync(subject);
                            if (result != null)
                            {
                                if (result.Status == (byte)Status.Active && model.IsRowAction)
                                {
                                    response.Message = "Subject Activated Successfully.";
                                    response.StatusCode = (byte)StatusCode.Success;
                                }
                                else if (result.Status == (byte)Status.InActive && model.IsRowAction)
                                {
                                    response.Message = "Subject Deactivated Successfully.";
                                    response.StatusCode = (byte)StatusCode.Success;
                                }
                                else
                                {
                                    response.ResponseObj = result;
                                    response.Message = "Subject has been updated successfully";
                                    response.StatusCode = (byte)StatusCode.Success;
                                }
                            }
                            auditLog.Result = "Success";
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
                response.Message = "Failed To Updated Campus! Please try again...";
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public async Task<ResponseMessage> DeleteSubject(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Subject subject = await subjectRepository.GetAsync(id);
                    if (subject != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Subject>(subject, "ExpertOfSubject", "SubjectId"))
                        {
                            await subjectRepository.DeleteAsync(subject);
                            auditLog.Action = "Subject:Delete record with id " + subject.Id;
                            auditLog.Result = "Success";
                            response.Message = "Subject Has been Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = subject;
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
                        response.Message = "Not found any Subject";
                        response.StatusCode = (byte)StatusCode.NotFound;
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
        public async Task<ResponseMessage> SearchSubject(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Subject subject = await subjectRepository.GetAsync(id);
                    if (subject != null && DataController.IsReturnable(subject, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = subject;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Subject> subjects = await DataController.GetDataList<Subject>(token);
                    if (subjects.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = subjects;
                    }
                    else
                    {
                        response.Message = "Not found any subject";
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
        public async Task<ResponseMessage> searchSubjectForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<SubjectViewModel> subjectViewModels = new List<SubjectViewModel>();
                (List<Subject> subjects, long count) = await TableDataProvider.GetTableData2<Subject>(request.Content, token);
                if (subjects.Count > 0)
                {
                    foreach (Subject subject in subjects)
                    {
                        SubjectDetailsViewModel subjectViewModel = new SubjectDetailsViewModel
                        {
                            Id = subject.Id,
                            SubjectNo = subject.SubjectNo,
                            SubjectName = subject.SubjectName,
                            InstituteId = subject.InstituteId,
                            InstituteName = subject.InstituteId > 0 ? instituteRepository.Get(subject.InstituteId).InstituteName : null,
                            CampusName = subject.CampusId > 0 ? campusesRepository.Get(subject.CampusId).CampusName : null,
                            CampusId = subject.CampusId,
                            Status = subject.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(subject.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(subject, "ExpertOfSubject", "SubjectId")
                        };
                        subjectViewModels.Add(subjectViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = subjectViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Subject>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SubjectDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Subject subject = await subjectRepository.GetAsync(id);
                    if (subject != null)
                    {
                        SubjectDetailsViewModel subjectDetailsViewModel = new SubjectDetailsViewModel
                        {
                            Id = subject.Id,
                            SubjectName = subject.SubjectName,
                            CampusName = subject.CampusId > 0 ? campusesRepository.Get(subject.CampusId).CampusName : "For All Campuses",
                            ActionHistory = HistoryDetector.GetHistory(subject.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(subject.Status)
                        };
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = subjectDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                auditLog.Result = "Success";
                auditLog.Action = "Subject:Search Details for id " + id;
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response, auditLog);
            }
            AuditLogger.Log(auditLog, httpRequest, token);
            return response;
        }
        public SubjectViewModel AsignDataToSubjectViewModel(Subject subject)
        {
            SubjectViewModel subjectViewModel = new SubjectViewModel
            {
                Id = subject.Id,
                CampusId = subject.CampusId,
                SubjectName = subject.SubjectName,
                InstituteId = subject.InstituteId,
                ActionHistory = subject.ActionHistory,
                Status = subject.Status,

            };
            return subjectViewModel;
        }
    }
}
