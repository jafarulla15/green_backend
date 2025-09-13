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
    public class ExamScheduleBLL
    {
        private readonly IRepository<ExamSchedule> examScheduleRepository;
        private readonly IRepository<ExamApplicable> examApplicableRepository;
        private readonly IRepository<ExamSetting> examSettingRepository;
        private readonly IRepository<ExamName> examNameRepository;
        private readonly IRepository<ExamineCommittee> examineCommitteeRepository;

        public ExamScheduleBLL(IRepository<ExamSchedule> examScheduleRepository, IRepository<ExamApplicable> examApplicableRepository,
            IRepository<ExamSetting> examSettingRepository, IRepository<ExamName> examNameRepository,
            IRepository<ExamineCommittee> examineCommitteeRepository)
        {
            this.examScheduleRepository = examScheduleRepository;
            this.examApplicableRepository = examApplicableRepository;
            this.examSettingRepository = examSettingRepository;
            this.examNameRepository = examNameRepository;
            this.examineCommitteeRepository = examineCommitteeRepository;
        }
        public async Task<ResponseMessage> CreateExamSchedule(ExamScheduleViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ExamSchedule>
                    (await examScheduleRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ExamSchedule examSchedule = new ExamSchedule();
                examSchedule.Id = codeAndId.Id + 1;
                examSchedule.InstituteId = token.InstituteID;
                examSchedule.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                examSchedule.ExamScheduleNo = codeAndId.No;
                examSchedule.ApplicableExamId = model.ApplicableExamId;
                examSchedule.ObjExamScheduleDetails = model.ExamScheduleDetails;
                examSchedule.Status = (byte)ExamScheduleStatus.Saved;
                (examSchedule, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamSchedule>("Create", examSchedule, token);
                ExamSchedule result = await examScheduleRepository.AddAsync(examSchedule);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Exam Schedule Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam Schedule! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamSchedule(ExamScheduleViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {

                ExamSchedule examSchedule = await examScheduleRepository.GetAsync((long)model.Id);
                ExamSchedule oldExamSchedule = HistoryDetector.CloneObject<ExamSchedule>(examSchedule);
                if (examSchedule != null)
                {
                    bool isChanges = false;
                    examSchedule.Status = model.Status > 0 ? (byte)model.Status : examSchedule.Status;
                    if (!string.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (examSchedule, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExamSchedule>(model.ActionName, examSchedule, token);
                    }
                    else if (model.Status == (byte)ExamScheduleStatus.Saved || (model.Status == 0 || model.Status == null))
                    {
                        examSchedule.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        examSchedule.ObjExamScheduleDetails = model.ExamScheduleDetails;
                        examSchedule = HistoryDetector.ObjectChangeDetector<ExamSchedule>(oldExamSchedule, examSchedule, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        ExamSchedule result = await examScheduleRepository.UpdateAsync(examSchedule);

                        EmployeeViewModel employee = null;
                        if (token.PersonTypeId == (byte)PersonType.Employee)
                        {
                            employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                        }
                        response.Message = AppHelper.GetResponseMessage<ExamSchedule>(model.ActionName) + " With ID: " + result.ExamScheduleNo;
                        response.ResponseObj = await GetTableData(result, employee, accessToken);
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
                response.Message = "Failed To Update Exam Schedule Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteExamSchedule(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamSchedule examSchedule = await examScheduleRepository.GetAsync(id);
                    if (examSchedule != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ExamSchedule>(examSchedule))
                        {
                            await examScheduleRepository.DeleteAsync(examSchedule);
                            response.Message = "Exam Schedule Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = examSchedule;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Exam Schedule";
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
        public async Task<ResponseMessage> SearchExamSchedule(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamSchedule examSchedule = await examScheduleRepository.GetAsync(id);
                    if (examSchedule != null && DataController.IsReturnable(examSchedule, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examSchedule;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ExamSchedule> examSchedules = await DataController.GetDataList<ExamSchedule>(token);
                    if (examSchedules.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examSchedules;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Schedule";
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

        public async Task<ResponseMessage> searchExamScheduleForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token, string accessToken)
        {
            try
            {
                (List<ExamSchedule> examSchedules, long count) = await TableDataProvider.GetTableData2<ExamSchedule>(request.Content, token);
                List<ExamScheduleDetailsViewModel> examScheduleDetailsViewModels = new List<ExamScheduleDetailsViewModel>();

                EmployeeViewModel employee = null;
                if (token.PersonTypeId == (byte)PersonType.Employee)
                {
                    employee = await ApiHelper.ApiPostAsync<EmployeeViewModel>(token.PersonId.ToString(), "Employee/search", accessToken);
                }
                if (examSchedules.Count > 0)
                {
                    foreach (ExamSchedule examSchedule in examSchedules)
                    {
                        examScheduleDetailsViewModels.Add(await GetTableData(examSchedule, employee, accessToken));
                    }
                }
                response.ResponseObj = new
                {
                    data = examScheduleDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<ExamScheduleStatus, ExamSchedule>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ExamScheduleDetailsViewModel> GetTableData(ExamSchedule examSchedule, EmployeeViewModel employee, string accessToken)
        {
            ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examSchedule.ApplicableExamId);
            List<ExamineCommittee> examineCommittees = await examineCommitteeRepository.GetAsync();
            ExamineCommittee examineCommittee = examineCommittees.Find(x => x.ObjApplicableExamId.Contains(examSchedule.ApplicableExamId));
            ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);

            AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicable.AcademicYearId.ToString(), "AcademicYear/search", accessToken);

            ExamScheduleDetailsViewModel examScheduleDetailsViewModel = new ExamScheduleDetailsViewModel
            {
                Id = examSchedule.Id,
                ExamScheduleNo = examSchedule.ExamScheduleNo,
                ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                YearName = academicYear.YearName,
                ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(examSetting.ApplicableTypeId),
                Status = examSchedule.Status,
                InstituteId = examSchedule.InstituteId,
                CampusId = examSchedule.CampusId,
                StatusName = Formater.GetEnumValueDescription<ExamScheduleStatus>(examSchedule.Status),
                ActionHistory = await HistoryDetector.GetHistory(examSchedule.ActionHistory, accessToken),
                CreatedBy = examSchedule.ObjActionHistory.CreatedBy,
                Actions = new long?[]
                {
                    examSchedule.ObjActionHistory.RejectedBy,
                    examSchedule.ObjActionHistory.SubmittedBy,
                    examSchedule.ObjActionHistory.ApprovedBy
                }
            };
            if (employee != null && examineCommittee != null)
            {
                var ex = examineCommittee.ObjCommitteeMember.FirstOrDefault(x => x.ExaminerId == employee.Id);
                examScheduleDetailsViewModel.IsActionPerformable = ex != null;
                examScheduleDetailsViewModel.IsHeadOfCommittee = ex != null && ex.CommitteeDesignation ==
                    (byte)ExamineCommitteeDesignation.Chairman;
            }
            return examScheduleDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ExamSchedule examSchedule = await examScheduleRepository.GetAsync(id);

                    if (examSchedule != null)
                    {
                        ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examSchedule.ApplicableExamId);
                        ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                        AcademicYear academicYear = await ApiHelper.ApiPostAsync<AcademicYear>(examApplicable.AcademicYearId.ToString(), "AcademicYear/search", accessToken);
                        List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                        ExamScheduleDetailsViewModel examScheduleViewModel = new ExamScheduleDetailsViewModel
                        {
                            Id = examSchedule.Id,
                            ExamScheduleNo = examSchedule.ExamScheduleNo,
                            ClassName = classSubjects.Find(x => x.ClassSettingId == examSetting.ClassSettingId).ClassName,
                            ExamName = examNameRepository.Get(examSetting.ExamNameId).Name,
                            YearName = academicYear.YearName,
                            ApplicableTypeName = Formater.GetEnumValueDescription<ApplicableType>(examSchedule.Status),
                            ApplicableExamId = examSchedule.ApplicableExamId,
                            ActionHistory = await HistoryDetector.GetHistory(examSchedule.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<ExamScheduleStatus>(examSchedule.Status)
                        };
                        List<SubjectWiseExamScheduleModel> subjectWiseExamScheduleModels = new List<SubjectWiseExamScheduleModel>();
                        foreach (ExamScheduleDetailsModel schedule in examSchedule.ObjExamScheduleDetails)
                        {
                            ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == schedule.ExamSubjectId);
                            SubjectWiseExamScheduleModel subjectWiseExamScheduleModel = new SubjectWiseExamScheduleModel
                            {
                                SubjectNo = classSubject.SubjectNo,
                                SubjectCode = classSubject.SubjectCode,
                                ExamDateString = Formater.FormatDateddMMyyyy(schedule.ExamDate),
                                ExamSubjectName = classSubject.SubjectName,
                                ExamStartTimeString = Formater.FormatTime12Hour(schedule.ExamStartTime),
                                ExamEndTimeString = Formater.FormatTime12Hour(schedule.ExamEndTime),
                                SubjectStatus = schedule.SubjectStatus,
                                SubjectStatusName = Formater.GetEnumValueDescription<ExamSubjectSchedule>(schedule.SubjectStatus)
                            };
                            subjectWiseExamScheduleModels.Add(subjectWiseExamScheduleModel);
                        }
                        examScheduleViewModel.SubjectWiseExamSchedule = subjectWiseExamScheduleModels;
                        response.ResponseObj = examScheduleViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Exam Schedule";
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
                ExamSchedule examSchedule = await examScheduleRepository.GetAsync(id);
                List<ExamApplicableDetailsViewModel> examApplicableDetailsViewModels = new List<ExamApplicableDetailsViewModel>();
                ExamApplicable examApplicable = await examApplicableRepository.GetAsync(examSchedule.ApplicableExamId);
                ExamSetting examSetting = await examSettingRepository.GetAsync(examApplicable.ExamSettingId);
                ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                {
                    Id = examApplicable.Id,
                    Name = examApplicable.ExamApplicableNo + " " + examNameRepository.Get(examSetting.ExamNameId).Name
                        + " " + Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId)
                };
                List<ApplicableDetailsViewModel> applicableDetailsViewModels = new List<ApplicableDetailsViewModel>();
                List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                foreach (var item in examSchedule.ObjExamScheduleDetails)
                {
                    ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == item.ExamSubjectId);
                    ApplicableDetailsViewModel applicableDetailsViewModel = new ApplicableDetailsViewModel
                    {
                        Id = (long)classSubject.Id,
                        ClassSubjectName = classSubject.SubjectName
                    };
                    applicableDetailsViewModels.Add(applicableDetailsViewModel);
                }
                examApplicableDetailsViewModel.ApplicableDetailsViewModels = applicableDetailsViewModels;
                examApplicableDetailsViewModels.Add(examApplicableDetailsViewModel);
                response.ResponseObj = new { examSchedule, lstExamApplicables = examApplicableDetailsViewModels };
            }
            catch (Exception e)
            {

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
                    x.CampusId == token.CampusID && x.InstituteId == token.InstituteID && x.ClassSettingId == keys.ClassSettingId);

                List<ExamSchedule> examSchedules = await examScheduleRepository.FilterListAsync(x =>
                    x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);

                List<ExamApplicable> examApplicables = await examApplicableRepository.FilterListAsync(x =>
                    examSettings.Select(y => y.Id).Contains(x.ExamSettingId) && !examSchedules.Select(p => p.ApplicableExamId)
                    .Contains(x.Id) && x.AcademicYearId == keys.AcademicYearId);

                List<ExamApplicableDetailsViewModel> examApplicableDetails = new List<ExamApplicableDetailsViewModel>();
                List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                foreach (ExamApplicable item in examApplicables)
                {
                    ExamSetting examSetting = await examSettingRepository.GetAsync(item.ExamSettingId);
                    ExamApplicableDetailsViewModel examApplicableDetailsViewModel = new ExamApplicableDetailsViewModel
                    {
                        Id = item.Id,
                        Name = item.ExamApplicableNo + " " + examNameRepository.Get(examSetting.ExamNameId).Name
                            + " " + Formater.GetEnumValueDescription<ExamApplicableType>(examSetting.ApplicableTypeId)
                    };
                    List<ApplicableDetails> applicableDetails = JsonConvert.DeserializeObject<List<ApplicableDetails>>(item.ApplicableDetails);
                    List<ApplicableDetailsViewModel> applicableDetailsViewModels = new List<ApplicableDetailsViewModel>();
                    foreach (var sub in applicableDetails)
                    {
                        ApplicableDetailsViewModel applicableDetailsViewModel = new ApplicableDetailsViewModel
                        {
                            Id = sub.ClassSubjectId
                        };
                        ClassSubjectViewModel classSubject = classSubjects.Find(x => x.Id == sub.ClassSubjectId);
                        applicableDetailsViewModel.ClassSubjectName = classSubject.SubjectName;
                        applicableDetailsViewModels.Add(applicableDetailsViewModel);
                    }
                    examApplicableDetailsViewModel.ApplicableDetailsViewModels = applicableDetailsViewModels;
                    examApplicableDetails.Add(examApplicableDetailsViewModel);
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
    }
}
