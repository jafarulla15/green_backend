using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Education.Common;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class SubjectBLL
    {
        private readonly IRepository<Subject> subjectRepository;
        public SubjectBLL(IRepository<Subject> subjectRepository)
        {
            this.subjectRepository = subjectRepository;
        }
        public async Task<ResponseMessage> CreateSubject(SubjectViewModel model, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (model != null)
                {
                    CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Subject>(await subjectRepository.GetAsync(),
                        model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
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
                        response.Message = "Subject has been created successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Subjects! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateSubject(SubjectViewModel model, ResponseMessage response,
            UserAuthorization token)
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
                        subject = HistoryDetector.ObjectChangeDetector<Subject>(oldSubject, subject, token, out bool isChanges);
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
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Campus! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteSubject(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Subject subject = await subjectRepository.GetAsync(id);
                    if (subject != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<Subject>(subject, "ExpertOfSubject", "SubjectId"))
                        {
                            await subjectRepository.DeleteAsync(subject);
                            response.Message = "Subject Has been Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = subject;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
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
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchSubject(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Subject subject = await subjectRepository.GetAsync(id);
                    if (subject != null)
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
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchSubjectForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<SubjectDetailsViewModel> subjectDetailsViewModels = new List<SubjectDetailsViewModel>();
                (List<Subject> subjects, long count) = await TableDataProvider.GetTableData2<Subject>(request.Content, token);
                if (subjects.Count > 0)
                {
                    foreach (Subject subject in subjects)
                    {
                        SubjectDetailsViewModel subjectDetailsViewModel = new SubjectDetailsViewModel
                        {
                            Id = subject.Id,
                            SubjectNo = subject.SubjectNo,
                            SubjectName = subject.SubjectName,
                            InstituteId = subject.InstituteId,
                            CampusId = subject.CampusId,
                            Status = subject.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(subject.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(subject, "ExpertOfSubject", "SubjectId")
                        };
                        subjectDetailsViewModels.Add(subjectDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = subjectDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, Subject>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SubjectDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Subject subject = await subjectRepository.GetAsync(id);
                    if (subject != null)
                    {
                        SubjectDetailsViewModel subjectDetailsViewModel = new SubjectDetailsViewModel
                        {
                            Id = subject.Id,
                            SubjectNo = subject.SubjectNo,                            
                            SubjectName = subject.SubjectName,
                            ActionHistory = await HistoryDetector.GetHistory(subject.ActionHistory, accessToken),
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
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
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
