using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Examination.Common;
using Newtonsoft.Json;

namespace Examination.BLL
{
    public class ExamNameBLL
    {
        private readonly IRepository<ExamName> examNameRepository;
        public ExamNameBLL(IRepository<ExamName> examNameRepository)
        {
            this.examNameRepository = examNameRepository;
        }
        public async Task<ResponseMessage> CreateExamName(ExamNameViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamName>
                    (await examNameRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExamName examName = new ExamName();
                examName.Id = codeAndId.Id + 1;
                examName.InstituteId = token.InstituteID;
                examName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                examName.ExamNameNo = codeAndId.No;
                examName.Name = model.Name;
                examName.Status = (byte)Status.Active;
                (examName, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamName>("Create", examName, token);
                ExamName result = await examNameRepository.AddAsync(examName);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Exam Name Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam Name! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamName(ExamNameViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ExamName examName = await examNameRepository.GetAsync((long)model.Id);
                ExamName oldExamName = HistoryDetector.CloneObject<ExamName>(examName);
                if (examName != null)
                {
                    examName.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    examName.Name = model.Name;

                    examName = HistoryDetector.ObjectChangeDetector<ExamName>
                        (oldExamName, examName, token, out bool isChanges);
                    if (isChanges)
                    {
                        ExamName result = await examNameRepository.UpdateAsync(examName);
                        response.ResponseObj = result;
                        response.Message = "Exam Name Updated Successfully";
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
                response.Message = "Failed To Update Exam Name Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteExamName(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamName examName = await examNameRepository.GetAsync(id);
                    if (examName != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ExamName>(examName))
                        {
                            await examNameRepository.DeleteAsync(examName);
                            response.Message = "Exam Name Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = examName;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Exam Name";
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
        public async Task<ResponseMessage> SearchExamName(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamName examName = await examNameRepository.GetAsync(id);
                    if (examName != null && DataController.IsReturnable(examName, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examName;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamName> examNames = await DataController.GetDataList<ExamName>(token);
                    if (examNames.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examNames;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Name";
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
        public async Task<ResponseMessage> searchExamNameForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<ExamName> examNames, long count) = await TableDataProvider.GetTableData2<ExamName>(request.Content, token);
                List<ExamNameDetailsViewModel> examNameDetailsViewModels = new List<ExamNameDetailsViewModel>();

                if (examNames.Count > 0)
                {
                    foreach (ExamName examName in examNames)
                    {
                        ExamNameDetailsViewModel examNameDetailsViewModel = new ExamNameDetailsViewModel
                        {
                            Id = examName.Id,
                            ExamNameNo = examName.ExamNameNo,
                            Name = examName.Name,
                            Status = examName.Status,
                            InstituteId = examName.InstituteId,
                            CampusId = examName.CampusId,
                            StatusName = Formater.GetEnumValueDescription<Status>(examName.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(examName)
                        };
                        examNameDetailsViewModels.Add(examNameDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = examNameDetailsViewModels,
                    numberOfRow = count,
                    enumVal = TableDataProvider.GetAllStatusWithValue<Status, ExamName>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExamName examName = await examNameRepository.GetAsync(id);

                    if (examName != null && DataController.IsReturnable(examName, token))
                    {
                        ExamNameDetailsViewModel examNameViewModel = new ExamNameDetailsViewModel
                        {
                            Id = examName.Id,
                            ExamNameNo = examName.ExamNameNo,
                            Name = examName.Name,
                            ActionHistory = await HistoryDetector.GetHistory(examName.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(examName.Status)
                        };
                        response.ResponseObj = examNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Name";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
