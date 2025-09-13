using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Examination.Common;
using Newtonsoft.Json;

namespace Examination.BLL
{
    public class ExamQuestionBLL
    {
        private readonly IRepository<ExamQuestion> examQuestionRepository;
        private readonly IRepository<ExamName> examNameRepository;
        private readonly IRepository<Examiner> examinerRepository;
        private readonly IRepository<ExamApplicable> examApplicableRepository;
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly IRepository<ExamineCommittee> examineCommitteeRepository;
        private readonly ExaminerBLL examinerBLL;
        private readonly ExamineSettingBLL examineSettingBLL;
        private readonly IRepository<ExamSettingDetails> examSettingDetailsRepository;

        public ExamQuestionBLL(IRepository<ExamQuestion> examQuestionRepository, IRepository<ExamName> examNameRepository,
             IRepository<Examiner> examinerRepository, IRepository<ExamApplicable> examApplicableRepository,
             IRepository<ExamSetting> examSettingRepository, IRepository<ExamineCommittee> examineCommitteeRepository,
             ExaminerBLL examinerBLL, ExamineSettingBLL examineSettingBLL,
             IRepository<ExamSettingDetails> examSettingDetailsRepository)
        {
            this.examQuestionRepository = examQuestionRepository;
            this.examNameRepository = examNameRepository;
            this.examinerRepository = examinerRepository;
            this.examApplicableRepository = examApplicableRepository;
            this.examSettingRepository = examSettingRepository;
            this.examineCommitteeRepository = examineCommitteeRepository;
            this.examinerBLL = examinerBLL;
            this.examineSettingBLL = examineSettingBLL;
            this.examSettingDetailsRepository = examSettingDetailsRepository;
        }
        public async Task<ResponseMessage> CreateExamQuestion(ExamQuestionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamQuestion>
                    (await examQuestionRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExamQuestion examQuestion = new ExamQuestion();
                examQuestion.Id = codeAndId.Id + 1;
                examQuestion.InstituteId = token.InstituteID;
                examQuestion.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                examQuestion.ExamQuestionNo = codeAndId.No;
                examQuestion.ExamApplicableId = model.ExamApplicableId;
                examQuestion.AcademicYearId = model.AcademicYearId;
                examQuestion.ClassSubjectId = model.ClassSubjectId;
                examQuestion.Question = model.Question;
                examQuestion.Status = (byte)ExamQuestionStatus.Saved;
                (examQuestion, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamQuestion>("Create", examQuestion, token);
                ExamQuestion result = await examQuestionRepository.AddAsync(examQuestion);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Exam Question Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam Question! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamQuestion(ExamQuestionViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                ExamQuestion examQuestion = await examQuestionRepository.GetAsync((long)model.Id);
                ExamQuestion oldExamQuestion = HistoryDetector.CloneObject<ExamQuestion>(examQuestion);
                if (examQuestion != null)
                {
                    examQuestion.Status = model.Status > 0 ? (byte)model.Status : examQuestion.Status;
                    if (model.Status == (byte)ExamQuestionStatus.Moderated)
                    {
                        examQuestion.Moderators = new List<long?> { token.UserID }.Concat(examQuestion.Moderators).ToList();
                        examQuestion.ModeratedDates = new List<DateTime?> { DateTime.UtcNow }.Concat(examQuestion.ModeratedDates).ToList();
                        if (await CheckIfAllCommitteeMemberPerformAction(examQuestion.Moderators, examQuestion.ExamApplicableId,
                            examQuestion.ObjActionHistory.SubmittedBy, accessToken, token))
                        {
                            examQuestion.Status = (byte)ExamQuestionStatus.Moderated;
                        }
                        else
                            examQuestion.Status = (byte)ExamQuestionStatus.Submitted;
                    }
                    else if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        (examQuestion, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamQuestion>(model.ActionName,
                            examQuestion, token, model.RejectReason);
                    }
                    else if (model.Status == (byte)ExamQuestionStatus.Saved || model.Status == 0 || model.Status == null)
                    {
                        examQuestion.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        examQuestion.ExamApplicableId = model.ExamApplicableId;
                        examQuestion.ClassSubjectId = model.ClassSubjectId;
                        examQuestion.Question = model.Question;

                        examQuestion = HistoryDetector.ObjectChangeDetector<ExamQuestion>
                            (oldExamQuestion, examQuestion, token, out bool isChanges);
                    }
                    ExamQuestion result = await examQuestionRepository.UpdateAsync(examQuestion);
                    response.Message = AppHelper.GetResponseMessage<ExamQuestion>(model.ActionName);
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Exam Question Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteExamQuestion(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamQuestion examQuestion = await examQuestionRepository.GetAsync(id);
                    if (examQuestion != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ExamQuestion>(examQuestion))
                        {
                            await examQuestionRepository.DeleteAsync(examQuestion);
                            response.Message = "Exam Question Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = examQuestion;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Exam Question";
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
        public async Task<ResponseMessage> SearchExamQuestion(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamQuestion examQuestion = await examQuestionRepository.GetAsync(id);
                    if (examQuestion != null && DataController.IsReturnable(examQuestion, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examQuestion;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamQuestion> examQuestions = await DataController.GetDataList<ExamQuestion>(token);
                    if (examQuestions.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examQuestions;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Question";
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
        public async Task<ResponseMessage> SearchExamQuestionForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                List<ExamQuestionDetailsViewModel> examQuestionDetailsViewModels = new List<ExamQuestionDetailsViewModel>();
                EmployeeViewModel employee = null;
                if (token.PersonTypeId == (byte)PersonType.Employee)
                {
                    employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                }
                (List<ExamQuestion> examQuestions, List<AcademicYear> academicYears, long selectedAcademicYear) = await DataController.GetFilteredDataWithAcademicYears<ExamQuestion>
                    (request, token, accessToken);
                List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                foreach (ExamQuestion examQuestion in examQuestions)
                {
                    ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examQuestion.ExamApplicableId);
                    ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                    ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == examQuestion.ClassSubjectId);
                    ExamQuestionDetailsViewModel examQuestionDetailsViewModel = new ExamQuestionDetailsViewModel
                    {
                        Id = examQuestion.Id,
                        InstituteId = examQuestion.InstituteId,
                        CampusId = examQuestion.CampusId,
                        ExamQuestionNo = examQuestion.ExamQuestionNo,
                        ClassName = classSubject.ClassName,
                        ClassSubjectName = classSubjects.Find(x => x.Id == examQuestion.ClassSubjectId).SubjectName,
                        ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                        Question = examQuestion.Question,
                        Status = examQuestion.Status,
                        CreatedBy = examQuestion.ObjActionHistory.CreatedBy,
                        StatusName = Formater.GetEnumValueDescription<ExamQuestionStatus>(examQuestion.Status),
                        Actions = new long?[]
                        {
                                examQuestion.ObjActionHistory.RejectedBy,
                                examQuestion.ObjActionHistory.SubmittedBy,
                                examQuestion.ObjActionHistory.PublishedBy
                        },
                        IsModerated = examQuestion.Moderators.Contains(token.UserID)
                    };
                    if (employee != null)
                    {
                        List<ExamineCommittee> examineCommittees = await examineCommitteeRepository.GetAsync();
                        ExamineCommittee examineCommittee = examineCommittees.Find(x => x.ObjApplicableExamId.Contains(examQuestion.ExamApplicableId));
                        var ex = examineCommittee.ObjCommitteeMember.FirstOrDefault(x => x.ExaminerId == employee.Id);
                        examQuestionDetailsViewModel.IsActionPerformable = ex != null;
                        examQuestionDetailsViewModel.IsHeadOfCommittee = ex != null && ex.CommitteeDesignation ==
                            (byte)ExamineCommitteeDesignation.Chairman;
                    }
                    if (examQuestion.Moderators != null && examQuestion.Moderators.Count > 0)
                    {
                        examQuestionDetailsViewModel.Actions = examQuestionDetailsViewModel.Actions
                            .Concat(examQuestion.Moderators.ToArray()).ToArray();
                    }
                    examQuestionDetailsViewModels.Add(examQuestionDetailsViewModel);
                }
                response.ResponseObj = new { tableData = examQuestionDetailsViewModels, academicYears, selectedAcademicYear };
                response.StatusCode = (byte)StatusCode.Success;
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
                    ExamQuestion examQuestion = await examQuestionRepository.GetAsync(id);
                    ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examQuestion.ExamApplicableId);
                    ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                    ClassSubjectViewModel classSubject = await ApiHelper.ApiPostAsync<ClassSubjectViewModel>(examQuestion.ClassSubjectId.ToString(), "ClassSubject/search", accessToken);
                    CampusesDetailsViewModel campuses = await ApiHelper.ApiPostAsync<CampusesDetailsViewModel>(examQuestion.CampusId.ToString(), "Campuses/search", accessToken);
                    if (examQuestion != null)
                    {
                        ExamScheduleAndMark examScheduleAndMark = examApplicable.ObjApplicableDetails
                            .Find(x => x.ClassSubjectId == examQuestion.ClassSubjectId).ExamScheduleAndMark;
                        string[] times = examScheduleAndMark.Time.Split(":");
                        ExamQuestionDetailsViewModel examQuestionViewModel = new ExamQuestionDetailsViewModel
                        {
                            Id = examQuestion.Id,
                            InstituteName = campuses.InstituteName,
                            CampusName = campuses.CampusName,
                            InstituteLogoView = campuses.CampusLogoView,
                            ClassSubjectName = classSubject.SubjectName,
                            ClassName = classSubject.ClassName,
                            ExamDuration = times[0] + "hours " + times[1] + "minutes",
                            TotalMark = MarkCounter.CountTotalMark(examScheduleAndMark.MarkDetails),
                            ActionHistory = await HistoryDetector.GetHistory(examQuestion.ActionHistory, accessToken)
                        };
                        List<MainQuestion> mainQuestion = JsonConvert.DeserializeObject<List<MainQuestion>>(examQuestion.Question);
                        List<MainQuestion> mainQuestions = new List<MainQuestion>();
                        foreach (var questions in mainQuestion)
                        {
                            List<SubQuestion> subQuestions = new List<SubQuestion>();
                            foreach (var option in questions.Option)
                            {
                                SubQuestion subQuestion = new SubQuestion
                                {
                                    OptionNo = option.OptionNo,
                                    Question = option.Question,
                                    Mark = option.Mark
                                };
                                subQuestions.Add(subQuestion);
                            }
                            MainQuestion mainQues = new MainQuestion
                            {
                                Question = questions.Question,
                                Mark = questions.Mark,
                                Option = subQuestions,
                                HasSubQues = questions.HasSubQues
                            };
                            mainQuestions.Add(mainQues);
                        }
                        examQuestionViewModel.MainQuestion = mainQuestions;
                        response.ResponseObj = examQuestionViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Question";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExamApplicable(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                var keys = JsonConvert.DeserializeObject<ApplicableExamSearchViewModel>(requestObject.Content);

                List<ExamSetting> examSettings = await examSettingRepository.FilterListAsync(x =>
                    x.CampusId == token.CampusID && x.InstituteId == token.InstituteID
                    && x.ClassSettingId == keys.ClassSettingId && x.Status == (byte)ExamSettingStatus.Approved);

                List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x =>
                    examSettings.Select(y => y.Id).Contains(x.ExamSettingId) && x.AcademicYearId == keys.AcademicYearId);

                List<ExamApplicableDetailsViewModel> examApplicableDetails = new List<ExamApplicableDetailsViewModel>();
                foreach (ExamApplicable item in examApplicables)
                {
                    ExamSetting examSetting = await examSettingRepository.GetAsync(item.ExamSettingId);

                    ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                    {
                        Id = item.Id,
                        Name = examNameRepository.Get(examSetting.ExamNameId).Name
                    };
                    List<ApplicableDetails> applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(item.ApplicableDetails);
                    List<ApplicableDetailsViewModel> applicableDetailsViewModels = new List<ApplicableDetailsViewModel>();

                    List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                    foreach (var sub in applicableDetails)
                    {
                        ExamQuestion examQuestion = await examQuestionRepository.FilterOneAsync(x =>
                            x.ClassSubjectId == sub.ClassSubjectId && x.ExamApplicableId == item.Id);
                        if (examQuestion == null)
                        {
                            ApplicableDetailsViewModel applicableDetailsViewModel = new ApplicableDetailsViewModel
                            {
                                Id = sub.ClassSubjectId
                            };
                            applicableDetailsViewModel.ClassSubjectName = classSubjects.Find(x => x.Id == sub.ClassSubjectId).SubjectName;
                            applicableDetailsViewModels.Add(applicableDetailsViewModel);
                        }
                    }
                    if (applicableDetailsViewModels.Count > 0)
                    {
                        examApplicableDetailsViewModel.ApplicableDetailsViewModels = applicableDetailsViewModels;
                        examApplicableDetails.Add(examApplicableDetailsViewModel);
                    }
                }
                if (examApplicableDetails.Count > 0)
                    response.ResponseObj = examApplicableDetails;
                else
                    response.Message = "Not found any exam applicable of this class";
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExamSetting(RequestMessage requestObject, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var keys = JsonConvert.DeserializeObject<ApplicableExamSearchViewModel>(requestObject.Content);

                ExamApplicable examApplicable = await examApplicableRepository.FilterOneAsync(x =>
                    x.Id == keys.ExamApplicableId);

                ExamSetting examSettings = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                var examSettingDetails = await examSettingDetailsRepository.FilterOneAsync(e =>
                    e.ExamSettingId == examSettings.Id && e.ClassSubjectId == keys.ClassSubjectId);


                response.ResponseObj = examSettingDetails;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
           ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                Examiner examiner = await examinerRepository.FilterOneAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID &&
                x.PersonId == token.PersonId && token.PersonTypeId == (byte)ExaminerEnum.NonEmployee);
                if (examiner != null)
                {
                    ResponseMessage responseMessage = await examineSettingBLL.SearchAddData(requestMessage, response, token, accessToken);
                    response.ResponseObj = responseMessage.ResponseObj;
                }
                else
                {
                    response.ResponseObj = false;
                    response.Message = "Only examiner can distribute number.";
                    response.StatusCode = (byte)StatusCode.Failed;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchUpdateData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestMessage.Content);
                if (id > 0)
                {
                    ExamQuestion examQuestion = await examQuestionRepository.GetAsync(id);

                    ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examQuestion.ExamApplicableId);

                    List<ExamApplicableDetailsViewModel> examApplicableDetails = new List<ExamApplicableDetailsViewModel>();
                    ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                    ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                    {
                        Id = examApplicable.Id,
                        Name = examNameRepository.Get(examSetting.ExamNameId).Name
                    };
                    ClassSubjectViewModel classSubject = await ApiHelper.ApiPostAsync<ClassSubjectViewModel>(examQuestion.ClassSubjectId.ToString(), "ClassSubject/search", accessToken);
                    ApplicableDetailsViewModel applicableDetailsViewModel = new ApplicableDetailsViewModel
                    {
                        Id = (long)classSubject.Id,
                        ClassSubjectName = classSubject.SubjectName
                    };
                    examApplicableDetailsViewModel.ApplicableDetailsViewModels = new List<ApplicableDetailsViewModel>{
                    applicableDetailsViewModel };
                    examApplicableDetails.Add(examApplicableDetailsViewModel);
                    response.ResponseObj = new { examQuestion, lstExamApplicables = examApplicableDetails };
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<bool> CheckIfAllCommitteeMemberPerformAction(List<long?> membersId, long examApplicableId, long? submittedBy, string accessToken,
            UserAuthorization token)
        {
            ExamineCommittee examineCommittee = await examineCommitteeRepository.FilterOneAsync(x
                => x.ObjApplicableExamId.Contains(examApplicableId));
            bool result = false;
            if (examineCommittee != null)
            {
                List<long> examinersId = new List<long>();

                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                foreach (long moderator in membersId)
                {
                    if (token.UserID == moderator)
                    {
                        Employee employee = null;
                        if (token.PersonTypeId == (byte)PersonType.Employee)
                        {
                            employee = employees.Find(x => x.Id == token.PersonId);
                        }
                        if (employee != null)
                        {
                            examinersId.Add(employee.Id);
                        }
                    }
                }
                foreach (ExamCommitteeMemberViewModel memberViewModel in examineCommittee.ObjCommitteeMember)
                {
                    result = examinersId.Contains(memberViewModel.ExaminerId);
                    if (!result && submittedBy != null)
                    {
                        Examiner examiner = await examinerBLL.CheckIfExaminer((long)submittedBy, token);
                        if (examiner != null && examiner.Id == memberViewModel.ExaminerId)
                        {
                            continue;
                        }
                        else
                            break;
                    }
                    else if (!result && submittedBy == null)
                        break;
                }
            }
            return result;
        }
    }
}
